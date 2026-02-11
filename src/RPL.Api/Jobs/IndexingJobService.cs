using Microsoft.Extensions.Options;
using Quartz;
using RPL.Api.Configuration;

namespace RPL.Api.Jobs;

public class IndexingJobService : IHostedService
{
    private readonly ISchedulerFactory _schedulerFactory;
    private readonly IOptions<RplOptions> _options;
    private readonly ILogger<IndexingJobService> _logger;

    public IndexingJobService(
        ISchedulerFactory schedulerFactory,
        IOptions<RplOptions> options,
        ILogger<IndexingJobService> logger)
    {
        _schedulerFactory = schedulerFactory;
        _options = options;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!_options.Value.RunOnStartup)
        {
            _logger.LogInformation("Skipping startup indexing (RunOnStartup=false)");
            return;
        }

        _logger.LogInformation("Triggering indexing job on startup");
        var scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
        await scheduler.TriggerJob(new JobKey("XmlIndexingJob"), cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
