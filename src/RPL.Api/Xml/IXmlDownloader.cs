namespace RPL.Api.Xml;

public interface IXmlDownloader
{
    Task<Stream> DownloadAsync(CancellationToken cancellationToken = default);
}
