using Microsoft.Extensions.Logging;
using Moq;
using Quartz;
using RPL.Api.Jobs;
using RPL.Api.Models;
using RPL.Api.Search;
using RPL.Api.Xml;

namespace RPL.Api.Tests.Jobs;

public class XmlIndexingJobTests
{
    private readonly Mock<IXmlDownloader> _downloaderMock = new();
    private readonly Mock<IXmlParser> _parserMock = new();
    private readonly Mock<IMedicinalProductSearchService> _searchServiceMock = new();
    private readonly Mock<ILogger<XmlIndexingJob>> _loggerMock = new();
    private readonly Mock<IJobExecutionContext> _contextMock = new();
    private readonly XmlIndexingJob _job;

    public XmlIndexingJobTests()
    {
        _contextMock.Setup(c => c.CancellationToken).Returns(CancellationToken.None);
        _job = new XmlIndexingJob(
            _downloaderMock.Object,
            _parserMock.Object,
            _searchServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Execute_DownloadsXmlParsesAndRebuildsIndex()
    {
        var stream = new MemoryStream("<test/>"u8.ToArray());
        var products = new List<ProduktLeczniczy>
        {
            new() { Id = "1", NazwaProduktu = "Test" }
        };

        _downloaderMock.Setup(d => d.DownloadAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(stream);
        _parserMock.Setup(p => p.Parse(stream))
            .Returns(products);

        await _job.Execute(_contextMock.Object);

        _downloaderMock.Verify(d => d.DownloadAsync(It.IsAny<CancellationToken>()), Times.Once);
        _parserMock.Verify(p => p.Parse(stream), Times.Once);
        _searchServiceMock.Verify(s => s.RebuildIndex(products), Times.Once);
    }

    [Fact]
    public async Task Execute_DownloadFails_LogsErrorAndDoesNotThrow()
    {
        _downloaderMock.Setup(d => d.DownloadAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Connection failed"));

        // Should not throw
        await _job.Execute(_contextMock.Object);

        _searchServiceMock.Verify(s => s.RebuildIndex(It.IsAny<IEnumerable<ProduktLeczniczy>>()), Times.Never);
    }

    [Fact]
    public async Task Execute_ParseFails_LogsErrorAndDoesNotThrow()
    {
        var stream = new MemoryStream("<test/>"u8.ToArray());
        _downloaderMock.Setup(d => d.DownloadAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(stream);
        _parserMock.Setup(p => p.Parse(stream))
            .Throws(new InvalidOperationException("Parse error"));

        // Should not throw
        await _job.Execute(_contextMock.Object);

        _searchServiceMock.Verify(s => s.RebuildIndex(It.IsAny<IEnumerable<ProduktLeczniczy>>()), Times.Never);
    }
}
