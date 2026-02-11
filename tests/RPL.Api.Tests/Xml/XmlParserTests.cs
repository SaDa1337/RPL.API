using RPL.Api.Models;
using RPL.Api.Xml;

namespace RPL.Api.Tests.Xml;

public class XmlParserTests
{
    private readonly XmlParser _parser = new();

    private Stream GetSampleXmlStream()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "sample-products.xml");
        return File.OpenRead(path);
    }

    [Fact]
    public void Parse_ValidXml_ReturnsAllProducts()
    {
        using var stream = GetSampleXmlStream();
        var products = _parser.Parse(stream).ToList();
        Assert.Equal(5, products.Count);
    }

    [Fact]
    public void Parse_ProductAttributes_MappedCorrectly()
    {
        using var stream = GetSampleXmlStream();
        var product = _parser.Parse(stream).First();

        Assert.Equal("100001", product.Id);
        Assert.Equal("Paracetamol Hasco", product.NazwaProduktu);
        Assert.Equal("ludzki", product.RodzajPreparatu);
        Assert.Equal("Paracetamolum", product.NazwaPowszechnieStosowana);
        Assert.Equal("", product.NazwaPoprzedniaProduktu);
        Assert.Equal("500 mg", product.Moc);
        Assert.Equal("tabletki", product.NazwaPostaciFarmaceutycznej);
        Assert.Equal("Przedsi\u0119biorstwo Produkcji Farmaceutycznej Hasco-Lek S.A.", product.PodmiotOdpowiedzialny);
        Assert.Equal("NAR", product.TypProcedury);
        Assert.Equal("R/1234", product.NumerPozwolenia);
        Assert.Equal("2026-12-31", product.WaznoscPozwolenia);
        Assert.Equal("art. 10 ust. 1", product.PodstawaPrawna);
        Assert.Equal("NIE", product.ZakazStosowaniaUZwierzat);
        Assert.Equal("https://rejestry.ezdrowie.gov.pl/rpl/100001/ulotka", product.Ulotka);
        Assert.Equal("https://rejestry.ezdrowie.gov.pl/rpl/100001/chpl", product.Charakterystyka);
        Assert.Equal("Nowy", product.Status);
    }

    [Fact]
    public void Parse_SubstancjeCzynne_ParsedCorrectly()
    {
        using var stream = GetSampleXmlStream();
        var product = _parser.Parse(stream).First();

        Assert.Single(product.SubstancjeCzynne);
        Assert.Equal("Paracetamolum", product.SubstancjeCzynne[0]);
    }

    [Fact]
    public void Parse_MultipleSubstancjeCzynne_AllParsed()
    {
        using var stream = GetSampleXmlStream();
        var product = _parser.Parse(stream).First(p => p.Id == "100003");

        Assert.Equal(2, product.SubstancjeCzynne.Count);
        Assert.Contains("Amoxicillinum", product.SubstancjeCzynne);
        Assert.Contains("Acidum clavulanicum", product.SubstancjeCzynne);
    }

    [Fact]
    public void Parse_KodyATC_ParsedCorrectly()
    {
        using var stream = GetSampleXmlStream();
        var product = _parser.Parse(stream).First();

        Assert.Single(product.KodyATC);
        Assert.Equal("N02BE01", product.KodyATC[0]);
    }

    [Fact]
    public void Parse_MultipleKodyATC_AllParsed()
    {
        using var stream = GetSampleXmlStream();
        var product = _parser.Parse(stream).First(p => p.Id == "100003");

        Assert.Equal(2, product.KodyATC.Count);
        Assert.Contains("J01CA04", product.KodyATC);
        Assert.Contains("J01CR02", product.KodyATC);
    }

    [Fact]
    public void Parse_DrogiPodania_ParsedCorrectly()
    {
        using var stream = GetSampleXmlStream();
        var product = _parser.Parse(stream).First();

        Assert.Single(product.DrogiPodania);
        Assert.Equal("doustna", product.DrogiPodania[0]);
    }

    [Fact]
    public void Parse_Opakowania_ParsedAsGtinCodes()
    {
        using var stream = GetSampleXmlStream();
        var product = _parser.Parse(stream).First(p => p.Id == "100003");

        Assert.Equal(2, product.Opakowania.Count);
    }

    [Fact]
    public void Parse_MissingOptionalChildElements_DefaultToEmptyLists()
    {
        using var stream = GetSampleXmlStream();
        // Product 100004 has no kodyATC, drogiPodania, or opakowania
        var product = _parser.Parse(stream).First(p => p.Id == "100004");

        Assert.Empty(product.KodyATC);
        Assert.Empty(product.DrogiPodania);
        Assert.Empty(product.Opakowania);
    }

    [Fact]
    public void Parse_PolishCharacters_DecodedCorrectly()
    {
        using var stream = GetSampleXmlStream();
        var product = _parser.Parse(stream).First(p => p.Id == "100005");

        Assert.Equal("\u017cel", product.NazwaPostaciFarmaceutycznej);
        Assert.Equal("na sk\u00f3r\u0119", product.DrogiPodania[0]);
    }

    [Fact]
    public void Parse_PreviousProductName_MappedCorrectly()
    {
        using var stream = GetSampleXmlStream();
        var product = _parser.Parse(stream).First(p => p.Id == "100002");

        Assert.Equal("Ibuprom Forte", product.NazwaPoprzedniaProduktu);
    }

    [Fact]
    public void Parse_EmptyStream_ReturnsEmpty()
    {
        using var stream = new MemoryStream("<produktyLecznicze xmlns=\"http://rejestry.ezdrowie.gov.pl/rpl/eksport-danych-v6.0.0\" stanNaDzien=\"2025-01-01\"/>"u8.ToArray());
        var products = _parser.Parse(stream).ToList();
        Assert.Empty(products);
    }
}
