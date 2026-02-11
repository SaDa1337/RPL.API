using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using RPL.Api.Configuration;
using RPL.Api.Jobs;
using RPL.Api.Search;
using RPL.Api.Xml;

namespace RPL.Api.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _indexPath;

    public CustomWebApplicationFactory()
    {
        _indexPath = Path.Combine(Path.GetTempPath(), "RPL_IntTest_" + Guid.NewGuid());
        Directory.CreateDirectory(_indexPath);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove only the startup indexing service to prevent real downloads
            var descriptor = services.FirstOrDefault(d =>
                d.ImplementationType == typeof(IndexingJobService));
            if (descriptor != null)
                services.Remove(descriptor);

            // Disable RunOnStartup
            services.Configure<RplOptions>(opts => opts.RunOnStartup = false);

            // Replace index path with temp directory
            services.Configure<LuceneOptions>(opts =>
            {
                opts.IndexPath = _indexPath;
            });

            // Replace downloader with a fake that returns sample XML
            services.RemoveAll<IXmlDownloader>();
            services.AddSingleton<IXmlDownloader, FakeXmlDownloader>();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        try
        {
            if (Directory.Exists(_indexPath))
                Directory.Delete(_indexPath, recursive: true);
        }
        catch { }
    }
}

public class FakeXmlDownloader : IXmlDownloader
{
    public Task<Stream> DownloadAsync(CancellationToken cancellationToken = default)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "sample-products.xml");
        Stream stream = File.OpenRead(path);
        return Task.FromResult(stream);
    }
}
