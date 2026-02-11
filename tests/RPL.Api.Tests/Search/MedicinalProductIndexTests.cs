using Lucene.Net.Documents;
using Lucene.Net.Search;
using RPL.Api.Search;
using RPL.Api.Tests.TestHelpers;

namespace RPL.Api.Tests.Search;

public class MedicinalProductIndexTests : IDisposable
{
    private readonly MedicinalProductIndex _index;
    private readonly string _tempPath;

    public MedicinalProductIndexTests()
    {
        (_index, _tempPath) = TestIndexFactory.Create();
    }

    [Fact]
    public void CanOpenAndDisposeIndex()
    {
        // Just verifying construction + disposal doesn't throw
        Assert.NotNull(_index.Writer);
        Assert.NotNull(_index.Analyzer);
    }

    [Fact]
    public void CanWriteAndSearchDocument()
    {
        var doc = new Document
        {
            new StringField("id", "1", Field.Store.YES),
            new TextField("name", "test product", Field.Store.YES),
        };

        _index.Writer.AddDocument(doc);
        _index.Refresh();

        var searcher = _index.AcquireSearcher();
        try
        {
            var query = new TermQuery(new Lucene.Net.Index.Term("id", "1"));
            var results = searcher.Search(query, 10);
            Assert.Equal(1, results.TotalHits);
            Assert.Equal("test product", searcher.Doc(results.ScoreDocs[0].Doc).Get("name"));
        }
        finally
        {
            _index.ReleaseSearcher(searcher);
        }
    }

    [Fact]
    public void DeleteAll_ClearsIndex()
    {
        var doc = new Document
        {
            new StringField("id", "1", Field.Store.YES),
        };
        _index.Writer.AddDocument(doc);
        _index.Refresh();

        _index.DeleteAll();
        _index.Refresh();

        var searcher = _index.AcquireSearcher();
        try
        {
            var results = searcher.Search(new MatchAllDocsQuery(), 10);
            Assert.Equal(0, results.TotalHits);
        }
        finally
        {
            _index.ReleaseSearcher(searcher);
        }
    }

    public void Dispose()
    {
        _index.Dispose();
        TestIndexFactory.Cleanup(_tempPath);
    }
}
