using System.Text.Json;
using Lucene.Net.Index;
using Lucene.Net.Search;
using RPL.Api.Models;
using static RPL.Api.Search.MedicinalProductIndexConstants.Fields;

namespace RPL.Api.Search;

public class MedicinalProductSearchService : IMedicinalProductSearchService
{
    private readonly MedicinalProductIndex _index;

    public MedicinalProductSearchService(MedicinalProductIndex index)
    {
        _index = index;
    }

    public PagedResult<SearchResponse> SearchAllFields(string query, int page = 1, int pageSize = 25)
    {
        var terms = query.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (terms.Length == 0)
            return EmptyResult(page, pageSize);

        var boolQuery = new BooleanQuery();
        foreach (var term in terms)
        {
            boolQuery.Add(new WildcardQuery(new Term(AllSearchable, $"*{term}*")), Occur.MUST);
        }

        return ExecuteSearch(boolQuery, page, pageSize);
    }

    public PagedResult<SearchResponse> SearchByFields(
        string? nazwaProduktu = null,
        string? nazwaPowszechnieStosowana = null,
        string? nazwaPoprzedniaProduktu = null,
        string? nazwaPostaciFarmaceutycznej = null,
        string? podmiotOdpowiedzialny = null,
        string? substancjaCzynna = null,
        int page = 1,
        int pageSize = 25)
    {
        var boolQuery = new BooleanQuery();

        AddFieldQuery(boolQuery, NazwaProduktu, nazwaProduktu);
        AddFieldQuery(boolQuery, NazwaPowszechnieStosowana, nazwaPowszechnieStosowana);
        AddFieldQuery(boolQuery, NazwaPoprzedniaProduktu, nazwaPoprzedniaProduktu);
        AddFieldQuery(boolQuery, NazwaPostaciFarmaceutycznej, nazwaPostaciFarmaceutycznej);
        AddFieldQuery(boolQuery, PodmiotOdpowiedzialny, podmiotOdpowiedzialny);
        AddFieldQuery(boolQuery, SubstancjeCzynne, substancjaCzynna);

        if (boolQuery.Clauses.Count == 0)
            return EmptyResult(page, pageSize);

        return ExecuteSearch(boolQuery, page, pageSize);
    }

    public void RebuildIndex(IEnumerable<ProduktLeczniczy> products)
    {
        _index.DeleteAll();

        foreach (var product in products)
        {
            var doc = MedicinalProductDocumentBuilder.CreateDocument(product);
            _index.Writer.AddDocument(doc);
        }

        _index.Refresh();
    }

    private static void AddFieldQuery(BooleanQuery boolQuery, string fieldName, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        var terms = value.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var term in terms)
        {
            boolQuery.Add(new WildcardQuery(new Term(fieldName, $"*{term}*")), Occur.MUST);
        }
    }

    private PagedResult<SearchResponse> ExecuteSearch(Query query, int page, int pageSize)
    {
        var searcher = _index.AcquireSearcher();
        try
        {
            var topN = page * pageSize;
            var topDocs = searcher.Search(query, topN);
            var totalHits = topDocs.TotalHits;

            var skip = (page - 1) * pageSize;
            var items = new List<SearchResponse>();

            for (var i = skip; i < topDocs.ScoreDocs.Length && i < skip + pageSize; i++)
            {
                var scoreDoc = topDocs.ScoreDocs[i];
                var doc = searcher.Doc(scoreDoc.Doc);
                var json = doc.Get(JsonData);
                var product = JsonSerializer.Deserialize<ProduktLeczniczy>(json)!;

                items.Add(new SearchResponse
                {
                    Product = product,
                    Score = scoreDoc.Score
                });
            }

            return new PagedResult<SearchResponse>
            {
                Items = items,
                TotalCount = totalHits,
                Page = page,
                PageSize = pageSize,
            };
        }
        finally
        {
            _index.ReleaseSearcher(searcher);
        }
    }

    private static PagedResult<SearchResponse> EmptyResult(int page, int pageSize) => new()
    {
        Items = [],
        TotalCount = 0,
        Page = page,
        PageSize = pageSize,
    };
}
