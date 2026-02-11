namespace RPL.Api.Xml;

public class XmlDownloader : IXmlDownloader
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<XmlDownloader> _logger;

    public XmlDownloader(HttpClient httpClient, ILogger<XmlDownloader> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Stream> DownloadAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting XML download from {Url}", _httpClient.BaseAddress);

        var response = await _httpClient.GetAsync("", HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        _logger.LogInformation("XML download completed");
        return stream;
    }
}
