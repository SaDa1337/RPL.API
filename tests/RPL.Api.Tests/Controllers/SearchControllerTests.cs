using Microsoft.AspNetCore.Mvc;
using Moq;
using RPL.Api.Controllers;
using RPL.Api.Models;
using RPL.Api.Search;

namespace RPL.Api.Tests.Controllers;

public class SearchControllerTests
{
    private readonly Mock<IMedicinalProductSearchService> _searchServiceMock = new();
    private readonly SearchController _controller;

    public SearchControllerTests()
    {
        _controller = new SearchController(_searchServiceMock.Object);
    }

    private static PagedResult<SearchResponse> CreatePagedResult(int count = 1) => new()
    {
        Items = Enumerable.Range(0, count).Select(i => new SearchResponse
        {
            Product = new ProduktLeczniczy { Id = i.ToString(), NazwaProduktu = $"Product {i}" },
            Score = 1.0f
        }).ToList(),
        TotalCount = count,
        Page = 1,
        PageSize = 25,
    };

    // === GET /api/search ===

    [Fact]
    public void Search_ValidQuery_ReturnsOk()
    {
        _searchServiceMock.Setup(s => s.SearchAllFields("test", 1, 25))
            .Returns(CreatePagedResult());

        var result = _controller.Search("test");

        var okResult = Assert.IsType<OkObjectResult>(result);
        var data = Assert.IsType<PagedResult<SearchResponse>>(okResult.Value);
        Assert.Single(data.Items);
    }

    [Fact]
    public void Search_MissingQuery_ReturnsBadRequest()
    {
        var result = _controller.Search(null!);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Search_ShortQuery_ReturnsBadRequest()
    {
        var result = _controller.Search("a");
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Search_ClampsPageSize()
    {
        _searchServiceMock.Setup(s => s.SearchAllFields("test", 1, 100))
            .Returns(CreatePagedResult());

        _controller.Search("test", pageSize: 999);

        _searchServiceMock.Verify(s => s.SearchAllFields("test", 1, 100), Times.Once);
    }

    [Fact]
    public void Search_PageBelowOne_DefaultsToOne()
    {
        _searchServiceMock.Setup(s => s.SearchAllFields("test", 1, 25))
            .Returns(CreatePagedResult());

        _controller.Search("test", page: -1);

        _searchServiceMock.Verify(s => s.SearchAllFields("test", 1, 25), Times.Once);
    }

    // === GET /api/search/fields ===

    [Fact]
    public void SearchByFields_ValidField_ReturnsOk()
    {
        _searchServiceMock.Setup(s => s.SearchByFields("test", null, null, null, null, null, 1, 25))
            .Returns(CreatePagedResult());

        var result = _controller.SearchByFields(nazwaProduktu: "test");

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.IsType<PagedResult<SearchResponse>>(okResult.Value);
    }

    [Fact]
    public void SearchByFields_NoFields_ReturnsBadRequest()
    {
        var result = _controller.SearchByFields();
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void SearchByFields_MultipleFields_PassesAllToService()
    {
        _searchServiceMock.Setup(s => s.SearchByFields("prod", "common", null, null, "holder", null, 1, 25))
            .Returns(CreatePagedResult());

        _controller.SearchByFields(
            nazwaProduktu: "prod",
            nazwaPowszechnieStosowana: "common",
            podmiotOdpowiedzialny: "holder");

        _searchServiceMock.Verify(s => s.SearchByFields("prod", "common", null, null, "holder", null, 1, 25));
    }

    [Fact]
    public void SearchByFields_ClampsPageSize()
    {
        _searchServiceMock.Setup(s => s.SearchByFields("test", null, null, null, null, null, 1, 100))
            .Returns(CreatePagedResult());

        _controller.SearchByFields(nazwaProduktu: "test", pageSize: 500);

        _searchServiceMock.Verify(s => s.SearchByFields("test", null, null, null, null, null, 1, 100));
    }
}
