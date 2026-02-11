using RPL.Api.Models;

namespace RPL.Api.Search;

public interface IMedicinalProductSearchService
{
    PagedResult<SearchResponse> SearchAllFields(string query, int page = 1, int pageSize = 25);

    PagedResult<SearchResponse> SearchByFields(
        string? nazwaProduktu = null,
        string? nazwaPowszechnieStosowana = null,
        string? nazwaPoprzedniaProduktu = null,
        string? nazwaPostaciFarmaceutycznej = null,
        string? podmiotOdpowiedzialny = null,
        string? substancjaCzynna = null,
        int page = 1,
        int pageSize = 25);

    void RebuildIndex(IEnumerable<ProduktLeczniczy> products);
}
