using RPL.Api.Models;
using RPL.Api.Search;
using static RPL.Api.Search.MedicinalProductIndexConstants.Fields;

namespace RPL.Api.Tests.Search;

public class MedicinalProductDocumentBuilderTests
{
    private static ProduktLeczniczy CreateTestProduct() => new()
    {
        Id = "12345",
        NazwaProduktu = "Paracetamol Hasco",
        RodzajPreparatu = "ludzki",
        NazwaPowszechnieStosowana = "Paracetamolum",
        NazwaPoprzedniaProduktu = "Stary Paracetamol",
        Moc = "500 mg",
        NazwaPostaciFarmaceutycznej = "tabletki",
        PodmiotOdpowiedzialny = "Hasco-Lek S.A.",
        TypProcedury = "NAR",
        NumerPozwolenia = "R/1234",
        WaznoscPozwolenia = "2026-12-31",
        PodstawaPrawna = "art. 10",
        ZakazStosowaniaUZwierzat = "NIE",
        Ulotka = "https://example.com/ulotka",
        Charakterystyka = "https://example.com/chpl",
        Status = "Nowy",
        SubstancjeCzynne = ["Paracetamolum", "Kofeinum"],
        KodyATC = ["N02BE01"],
        DrogiPodania = ["doustna"],
        Opakowania = ["5909990123456|OTC|200001"]
    };

    [Fact]
    public void CreateDocument_SetsIdField()
    {
        var doc = MedicinalProductDocumentBuilder.CreateDocument(CreateTestProduct());
        Assert.Equal("12345", doc.Get(Id));
    }

    [Fact]
    public void CreateDocument_SetsAllSearchableFields()
    {
        var doc = MedicinalProductDocumentBuilder.CreateDocument(CreateTestProduct());

        Assert.Equal("Paracetamol Hasco", doc.Get(NazwaProduktu));
        Assert.Equal("Paracetamolum", doc.Get(NazwaPowszechnieStosowana));
        Assert.Equal("Stary Paracetamol", doc.Get(NazwaPoprzedniaProduktu));
        Assert.Equal("tabletki", doc.Get(NazwaPostaciFarmaceutycznej));
        Assert.Equal("Hasco-Lek S.A.", doc.Get(PodmiotOdpowiedzialny));
        Assert.Equal("Paracetamolum; Kofeinum", doc.Get(SubstancjeCzynne));
    }

    [Fact]
    public void CreateDocument_AllSearchableContainsAllSixFields()
    {
        var doc = MedicinalProductDocumentBuilder.CreateDocument(CreateTestProduct());

        // allSearchable is NOT stored, so doc.Get returns null
        // We verify it exists as an indexable field
        var field = doc.GetField(AllSearchable);
        Assert.NotNull(field);
        var value = field.GetStringValue();
        Assert.Contains("Paracetamol Hasco", value);
        Assert.Contains("Paracetamolum", value);
        Assert.Contains("Stary Paracetamol", value);
        Assert.Contains("tabletki", value);
        Assert.Contains("Hasco-Lek S.A.", value);
        Assert.Contains("Kofeinum", value);
    }

    [Fact]
    public void CreateDocument_JsonDataContainsFullObject()
    {
        var doc = MedicinalProductDocumentBuilder.CreateDocument(CreateTestProduct());
        var json = doc.Get(JsonData);

        Assert.NotNull(json);
        Assert.Contains("\"Id\":\"12345\"", json);
        Assert.Contains("\"NazwaProduktu\":\"Paracetamol Hasco\"", json);
        Assert.Contains("\"Moc\":\"500 mg\"", json);
        Assert.Contains("\"Paracetamolum\"", json);
        Assert.Contains("\"Kofeinum\"", json);
    }

    [Fact]
    public void CreateDocument_EmptySubstancje_NoError()
    {
        var product = CreateTestProduct() with { SubstancjeCzynne = [] };
        var doc = MedicinalProductDocumentBuilder.CreateDocument(product);
        Assert.Equal("", doc.Get(SubstancjeCzynne));
    }
}
