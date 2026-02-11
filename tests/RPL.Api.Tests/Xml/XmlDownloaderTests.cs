using System.Net;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using RPL.Api.Xml;

namespace RPL.Api.Tests.Xml;

public class XmlDownloaderTests
{
    private static (XmlDownloader Downloader, Mock<HttpMessageHandler> HandlerMock) CreateDownloader(
        HttpStatusCode statusCode = HttpStatusCode.OK,
        string content = "<test/>")
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(content)
            });

        var httpClient = new HttpClient(handlerMock.Object)
        {
            BaseAddress = new Uri("https://example.com/test.xml")
        };

        var logger = new Mock<ILogger<XmlDownloader>>();
        return (new XmlDownloader(httpClient, logger.Object), handlerMock);
    }

    [Fact]
    public async Task DownloadAsync_Success_ReturnsStream()
    {
        var (downloader, _) = CreateDownloader(content: "<produktyLecznicze/>");

        var stream = await downloader.DownloadAsync();

        Assert.NotNull(stream);
        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();
        Assert.Contains("produktyLecznicze", content);
    }

    [Fact]
    public async Task DownloadAsync_HttpError_ThrowsException()
    {
        var (downloader, _) = CreateDownloader(HttpStatusCode.InternalServerError);

        await Assert.ThrowsAsync<HttpRequestException>(() => downloader.DownloadAsync());
    }

    [Fact]
    public async Task DownloadAsync_CallsCorrectUrl()
    {
        var (downloader, handlerMock) = CreateDownloader();

        await downloader.DownloadAsync();

        handlerMock.Protected().Verify("SendAsync", Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.RequestUri!.ToString().StartsWith("https://example.com/")),
            ItExpr.IsAny<CancellationToken>());
    }
}
