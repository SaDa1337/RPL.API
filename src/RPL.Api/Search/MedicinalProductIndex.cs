using Lucene.Net.Analysis.Standard;
using Lucene.Net.Index;
using Lucene.Net.Search;
using Lucene.Net.Store;
using Lucene.Net.Util;
using Microsoft.Extensions.Options;
using RPL.Api.Configuration;

namespace RPL.Api.Search;

public class MedicinalProductIndex : IDisposable
{
    public const LuceneVersion AppLuceneVersion = LuceneVersion.LUCENE_48;

    private readonly FSDirectory _directory;
    private readonly StandardAnalyzer _analyzer;
    private readonly IndexWriter _writer;
    private SearcherManager _searcherManager;
    private bool _disposed;

    public MedicinalProductIndex(IOptions<LuceneOptions> options)
        : this(options.Value.IndexPath)
    {
    }

    public MedicinalProductIndex(string indexPath)
    {
        System.IO.Directory.CreateDirectory(indexPath);
        _directory = FSDirectory.Open(indexPath);
        _analyzer = new StandardAnalyzer(AppLuceneVersion);

        var config = new IndexWriterConfig(AppLuceneVersion, _analyzer)
        {
            OpenMode = OpenMode.CREATE_OR_APPEND
        };

        _writer = new IndexWriter(_directory, config);
        _writer.Commit(); // ensure segments file exists
        _searcherManager = new SearcherManager(_writer, true, null);
    }

    public StandardAnalyzer Analyzer => _analyzer;

    public IndexWriter Writer => _writer;

    public IndexSearcher AcquireSearcher()
    {
        _searcherManager.MaybeRefresh();
        return _searcherManager.Acquire();
    }

    public void ReleaseSearcher(IndexSearcher searcher)
    {
        _searcherManager.Release(searcher);
    }

    public void Refresh()
    {
        _writer.Commit();
        _searcherManager.MaybeRefresh();
    }

    public void DeleteAll()
    {
        _writer.DeleteAll();
        _writer.Commit();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _searcherManager?.Dispose();
        _writer?.Dispose();
        _analyzer?.Dispose();
        _directory?.Dispose();
    }
}
