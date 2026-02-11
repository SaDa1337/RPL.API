using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using RPL.Api.Search;
using RPL.Api.Xml;

namespace RPL.Api.Tests.Integration;

[Collection("Integration")]
public class SearchEndpointIntegrationTests
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public SearchEndpointIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();

        // Seed the index with test data
        using var scope = factory.Services.CreateScope();
        var searchService = scope.ServiceProvider.GetRequiredService<IMedicinalProductSearchService>();
        var parser = scope.ServiceProvider.GetRequiredService<IXmlParser>();
        var downloader = scope.ServiceProvider.GetRequiredService<IXmlDownloader>();
        using var stream = downloader.DownloadAsync().GetAwaiter().GetResult();
        var products = parser.Parse(stream).ToList();
        searchService.RebuildIndex(products);
    }

    [Fact]
    public async Task Search_ReturnsJsonWithCorrectStructure()
    {
        var response = await _client.GetAsync("/api/search?q=Paracetamol");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        Assert.True(doc.RootElement.TryGetProperty("items", out var items));
        Assert.True(items.GetArrayLength() > 0);
        Assert.True(doc.RootElement.TryGetProperty("totalCount", out _));
        Assert.True(doc.RootElement.TryGetProperty("page", out _));
        Assert.True(doc.RootElement.TryGetProperty("pageSize", out _));
        Assert.True(doc.RootElement.TryGetProperty("totalPages", out _));

        var firstItem = items[0];
        Assert.True(firstItem.TryGetProperty("product", out var product));
        Assert.True(firstItem.TryGetProperty("score", out _));
        Assert.True(product.TryGetProperty("id", out _));
        Assert.True(product.TryGetProperty("nazwaProduktu", out _));
    }

    [Fact]
    public async Task Search_FindsParacetamol()
    {
        var response = await _client.GetAsync("/api/search?q=Paracetamol");
        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var items = doc.RootElement.GetProperty("items");
        Assert.True(items.GetArrayLength() > 0);

        var productNames = items.EnumerateArray()
            .Select(i => i.GetProperty("product").GetProperty("nazwaProduktu").GetString())
            .ToList();
        Assert.Contains("Paracetamol Hasco", productNames);
    }

    [Fact]
    public async Task Search_MissingQuery_Returns400()
    {
        var response = await _client.GetAsync("/api/search");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SearchByFields_SingleField_ReturnsResults()
    {
        var response = await _client.GetAsync("/api/search/fields?podmiotOdpowiedzialny=Hasco");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        Assert.True(doc.RootElement.GetProperty("items").GetArrayLength() > 0);
    }

    [Fact]
    public async Task SearchByFields_NoFields_Returns400()
    {
        var response = await _client.GetAsync("/api/search/fields");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SearchByFields_MultipleFields_ReturnsFilteredResults()
    {
        var response = await _client.GetAsync(
            "/api/search/fields?nazwaPostaciFarmaceutycznej=tabletki&podmiotOdpowiedzialny=Pharmacia");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var items = doc.RootElement.GetProperty("items");
        Assert.True(items.GetArrayLength() > 0);

        // Should only contain US Pharmacia products with tabletki
        foreach (var item in items.EnumerateArray())
        {
            var podmiot = item.GetProperty("product").GetProperty("podmiotOdpowiedzialny").GetString();
            Assert.Contains("Pharmacia", podmiot!);
        }
    }

    [Fact]
    public async Task Search_Pagination_Works()
    {
        var response = await _client.GetAsync("/api/search?q=tabletki&page=1&pageSize=2");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        Assert.Equal(2, doc.RootElement.GetProperty("items").GetArrayLength());
        Assert.Equal(1, doc.RootElement.GetProperty("page").GetInt32());
        Assert.Equal(2, doc.RootElement.GetProperty("pageSize").GetInt32());
    }
}
