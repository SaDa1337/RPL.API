using System.Diagnostics;
using Quartz;
using RPL.Api.Search;
using RPL.Api.Xml;

namespace RPL.Api.Jobs;

[DisallowConcurrentExecution]
public class XmlIndexingJob : IJob
{
    private readonly IXmlDownloader _downloader;
    private readonly IXmlParser _parser;
    private readonly IMedicinalProductSearchService _searchService;
    private readonly ILogger<XmlIndexingJob> _logger;

    public XmlIndexingJob(
        IXmlDownloader downloader,
        IXmlParser parser,
        IMedicinalProductSearchService searchService,
        ILogger<XmlIndexingJob> logger)
    {
        _downloader = downloader;
        _parser = parser;
        _searchService = searchService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting XML indexing job");
        var sw = Stopwatch.StartNew();

        try
        {
            await using var stream = await _downloader.DownloadAsync(context.CancellationToken);
            var products = _parser.Parse(stream);
            _searchService.RebuildIndex(products);

            sw.Stop();
            _logger.LogInformation("XML indexing job completed in {ElapsedMs}ms", sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "XML indexing job failed after {ElapsedMs}ms", sw.ElapsedMilliseconds);
        }
    }
}
