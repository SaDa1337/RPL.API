using Quartz;
using RPL.Api.Configuration;
using RPL.Api.Jobs;
using RPL.Api.Search;
using RPL.Api.Xml;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/rpl-api-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 30)
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Quartz", Serilog.Events.LogEventLevel.Information)
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/rpl-api-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 30));

    // Configuration
    builder.Services.Configure<RplOptions>(builder.Configuration.GetSection(RplOptions.SectionName));
    builder.Services.Configure<LuceneOptions>(builder.Configuration.GetSection(LuceneOptions.SectionName));

    // XML services
    var rplOptions = builder.Configuration.GetSection(RplOptions.SectionName).Get<RplOptions>() ?? new RplOptions();
    builder.Services.AddHttpClient<IXmlDownloader, XmlDownloader>(client =>
    {
        client.BaseAddress = new Uri(rplOptions.XmlSourceUrl);
        client.Timeout = TimeSpan.FromSeconds(rplOptions.DownloadTimeoutSeconds);
    });
    builder.Services.AddSingleton<IXmlParser, XmlParser>();

    // Lucene
    builder.Services.AddSingleton<MedicinalProductIndex>();
    builder.Services.AddSingleton<IMedicinalProductSearchService, MedicinalProductSearchService>();

    // Quartz scheduling
    builder.Services.AddQuartz(q =>
    {
        var jobKey = new JobKey("XmlIndexingJob");
        q.AddJob<XmlIndexingJob>(opts => opts.WithIdentity(jobKey));

        q.AddTrigger(opts => opts
            .ForJob(jobKey)
            .WithIdentity("XmlIndexingJob-trigger")
            .WithCronSchedule(rplOptions.CronSchedule));
    });
    builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
    builder.Services.AddHostedService<IndexingJobService>();

    // API
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseSerilogRequestLogging();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }
