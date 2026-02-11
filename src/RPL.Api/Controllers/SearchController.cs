using Microsoft.AspNetCore.Mvc;
using RPL.Api.Models;
using RPL.Api.Search;

namespace RPL.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private const int MaxPageSize = 100;
    private readonly IMedicinalProductSearchService _searchService;

    public SearchController(IMedicinalProductSearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public IActionResult Search([FromQuery] string q, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2)
            return BadRequest(new { error = "Query parameter 'q' must be at least 2 characters." });

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var result = _searchService.SearchAllFields(q.Trim(), page, pageSize);
        return Ok(result);
    }

    [HttpGet("fields")]
    public IActionResult SearchByFields(
        [FromQuery] string? nazwaProduktu = null,
        [FromQuery] string? nazwaPowszechnieStosowana = null,
        [FromQuery] string? nazwaPoprzedniaProduktu = null,
        [FromQuery] string? nazwaPostaciFarmaceutycznej = null,
        [FromQuery] string? podmiotOdpowiedzialny = null,
        [FromQuery] string? substancjaCzynna = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25)
    {
        if (string.IsNullOrWhiteSpace(nazwaProduktu) &&
            string.IsNullOrWhiteSpace(nazwaPowszechnieStosowana) &&
            string.IsNullOrWhiteSpace(nazwaPoprzedniaProduktu) &&
            string.IsNullOrWhiteSpace(nazwaPostaciFarmaceutycznej) &&
            string.IsNullOrWhiteSpace(podmiotOdpowiedzialny) &&
            string.IsNullOrWhiteSpace(substancjaCzynna))
        {
            return BadRequest(new { error = "At least one search field must be provided." });
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var result = _searchService.SearchByFields(
            nazwaProduktu?.Trim(),
            nazwaPowszechnieStosowana?.Trim(),
            nazwaPoprzedniaProduktu?.Trim(),
            nazwaPostaciFarmaceutycznej?.Trim(),
            podmiotOdpowiedzialny?.Trim(),
            substancjaCzynna?.Trim(),
            page,
            pageSize);

        return Ok(result);
    }
}
