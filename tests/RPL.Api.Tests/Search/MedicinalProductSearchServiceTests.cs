using RPL.Api.Models;
using RPL.Api.Search;
using RPL.Api.Tests.TestHelpers;

namespace RPL.Api.Tests.Search;

public class MedicinalProductSearchServiceTests : IDisposable
{
    private readonly MedicinalProductIndex _index;
    private readonly string _tempPath;
    private readonly MedicinalProductSearchService _service;

    private static readonly List<ProduktLeczniczy> TestProducts =
    [
        new()
        {
            Id = "1",
            NazwaProduktu = "Paracetamol Hasco",
            NazwaPowszechnieStosowana = "Paracetamolum",
            NazwaPoprzedniaProduktu = "",
            NazwaPostaciFarmaceutycznej = "tabletki",
            PodmiotOdpowiedzialny = "Hasco-Lek S.A.",
            SubstancjeCzynne = ["Paracetamolum"],
        },
        new()
        {
            Id = "2",
            NazwaProduktu = "Ibuprom Max",
            NazwaPowszechnieStosowana = "Ibuprofenum",
            NazwaPoprzedniaProduktu = "Ibuprom Forte",
            NazwaPostaciFarmaceutycznej = "tabletki powlekane",
            PodmiotOdpowiedzialny = "US Pharmacia Sp. z o.o.",
            SubstancjeCzynne = ["Ibuprofenum"],
        },
        new()
        {
            Id = "3",
            NazwaProduktu = "Apap Noc",
            NazwaPowszechnieStosowana = "Paracetamolum + Diphenhydraminum",
            NazwaPoprzedniaProduktu = "",
            NazwaPostaciFarmaceutycznej = "tabletki powlekane",
            PodmiotOdpowiedzialny = "US Pharmacia Sp. z o.o.",
            SubstancjeCzynne = ["Paracetamolum", "Diphenhydraminum"],
        },
        new()
        {
            Id = "4",
            NazwaProduktu = "Amoxicillinum 123 Pharma",
            NazwaPowszechnieStosowana = "Amoxicillinum",
            NazwaPoprzedniaProduktu = "",
            NazwaPostaciFarmaceutycznej = "proszek do sporz\u0105dzania zawiesiny",
            PodmiotOdpowiedzialny = "123 Pharma Sp\u00f3\u0142ka z o.o.",
            SubstancjeCzynne = ["Amoxicillinum", "Acidum clavulanicum"],
        },
    ];

    public MedicinalProductSearchServiceTests()
    {
        (_index, _tempPath) = TestIndexFactory.Create();
        _service = new MedicinalProductSearchService(_index);
        _service.RebuildIndex(TestProducts);
    }

    // === SearchAllFields ===

    [Fact]
    public void SearchAllFields_FindsByNazwaProduktu()
    {
        var result = _service.SearchAllFields("Paracetamol");
        Assert.Contains(result.Items, x => x.Product.Id == "1");
    }

    [Fact]
    public void SearchAllFields_FindsBySubstancjaCzynna()
    {
        var result = _service.SearchAllFields("Ibuprofenum");
        Assert.Contains(result.Items, x => x.Product.Id == "2");
    }

    [Fact]
    public void SearchAllFields_FindsByPodmiotOdpowiedzialny()
    {
        var result = _service.SearchAllFields("Hasco");
        Assert.Contains(result.Items, x => x.Product.Id == "1");
    }

    [Fact]
    public void SearchAllFields_PartialMatch_FindsContains()
    {
        var result = _service.SearchAllFields("parace");
        Assert.True(result.TotalCount > 0, "Should find products containing 'parace'");
        Assert.Contains(result.Items, x => x.Product.Id == "1");
    }

    [Fact]
    public void SearchAllFields_CaseInsensitive()
    {
        var result = _service.SearchAllFields("PARACETAMOL");
        Assert.Contains(result.Items, x => x.Product.Id == "1");
    }

    [Fact]
    public void SearchAllFields_NoResults_ReturnsEmptyList()
    {
        var result = _service.SearchAllFields("zzzznonexistent");
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public void SearchAllFields_Pagination_ReturnsCorrectPage()
    {
        var result = _service.SearchAllFields("tabletki", page: 1, pageSize: 2);
        Assert.Equal(2, result.Items.Count);
        Assert.True(result.TotalCount >= 3);
    }

    [Fact]
    public void SearchAllFields_Pagination_SecondPage()
    {
        var page1 = _service.SearchAllFields("tabletki", page: 1, pageSize: 2);
        var page2 = _service.SearchAllFields("tabletki", page: 2, pageSize: 2);

        Assert.Equal(2, page1.Items.Count);
        Assert.True(page2.Items.Count > 0);

        var page1Ids = page1.Items.Select(x => x.Product.Id).ToHashSet();
        var page2Ids = page2.Items.Select(x => x.Product.Id).ToHashSet();
        Assert.Empty(page1Ids.Intersect(page2Ids));
    }

    [Fact]
    public void SearchAllFields_Pagination_TotalCountCorrect()
    {
        var result = _service.SearchAllFields("tabletki", page: 1, pageSize: 1);
        Assert.True(result.TotalCount >= 3);
        Assert.Single(result.Items);
    }

    [Fact]
    public void SearchAllFields_MultiWordQuery_MatchesBothTerms()
    {
        var result = _service.SearchAllFields("Paracetamol tabletki");
        Assert.Contains(result.Items, x => x.Product.Id == "1");
    }

    // === SearchByFields ===

    [Fact]
    public void SearchByFields_SingleField_ReturnsMatches()
    {
        var result = _service.SearchByFields(nazwaProduktu: "Ibuprom");
        Assert.Contains(result.Items, x => x.Product.Id == "2");
    }

    [Fact]
    public void SearchByFields_MultipleFields_AndsConditions()
    {
        var result = _service.SearchByFields(
            nazwaPostaciFarmaceutycznej: "tabletki",
            podmiotOdpowiedzialny: "Pharmacia");

        // Should find Ibuprom Max (id=2) and Apap Noc (id=3) — both US Pharmacia + tabletki
        Assert.All(result.Items, item =>
        {
            Assert.True(item.Product.Id == "2" || item.Product.Id == "3");
        });
        Assert.DoesNotContain(result.Items, x => x.Product.Id == "1");
    }

    [Fact]
    public void SearchByFields_NoMatchingField_ReturnsEmpty()
    {
        var result = _service.SearchByFields(nazwaProduktu: "zzzznonexistent");
        Assert.Empty(result.Items);
    }

    [Fact]
    public void SearchByFields_PartialMatch_Works()
    {
        var result = _service.SearchByFields(substancjaCzynna: "amoxic");
        Assert.Contains(result.Items, x => x.Product.Id == "4");
    }

    [Fact]
    public void SearchByFields_NazwaPoprzednia_FindsPreviousName()
    {
        var result = _service.SearchByFields(nazwaPoprzedniaProduktu: "Forte");
        Assert.Contains(result.Items, x => x.Product.Id == "2");
    }

    [Fact]
    public void SearchByFields_NazwaPowszechnieStosowana_Works()
    {
        var result = _service.SearchByFields(nazwaPowszechnieStosowana: "Ibuprofenum");
        Assert.Contains(result.Items, x => x.Product.Id == "2");
    }

    // === RebuildIndex ===

    [Fact]
    public void RebuildIndex_ReplacesExistingData()
    {
        var newProducts = new List<ProduktLeczniczy>
        {
            new() { Id = "99", NazwaProduktu = "NewProduct", SubstancjeCzynne = [] }
        };

        _service.RebuildIndex(newProducts);

        var result = _service.SearchAllFields("NewProduct");
        Assert.Single(result.Items);
        Assert.Equal("99", result.Items[0].Product.Id);

        // Old data should be gone
        var oldResult = _service.SearchAllFields("Paracetamol");
        Assert.Empty(oldResult.Items);
    }

    [Fact]
    public void RebuildIndex_EmptyCollection_ClearsIndex()
    {
        _service.RebuildIndex([]);

        var result = _service.SearchAllFields("Paracetamol");
        Assert.Empty(result.Items);
    }

    public void Dispose()
    {
        _index.Dispose();
        TestIndexFactory.Cleanup(_tempPath);
    }
}
