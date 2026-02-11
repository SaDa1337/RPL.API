using System.Xml;
using RPL.Api.Models;

namespace RPL.Api.Xml;

public class XmlParser : IXmlParser
{
    private const string Namespace = "http://rejestry.ezdrowie.gov.pl/rpl/eksport-danych-v6.0.0";

    public IEnumerable<ProduktLeczniczy> Parse(Stream xmlStream)
    {
        using var reader = XmlReader.Create(xmlStream, new XmlReaderSettings
        {
            IgnoreWhitespace = true,
            IgnoreComments = true
        });

        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element &&
                reader.LocalName == "produktLeczniczy" &&
                reader.NamespaceURI == Namespace)
            {
                yield return ParseProduktLeczniczy(reader);
            }
        }
    }

    private static ProduktLeczniczy ParseProduktLeczniczy(XmlReader reader)
    {
        var product = new ProduktLeczniczy
        {
            Id = reader.GetAttribute("id") ?? string.Empty,
            NazwaProduktu = reader.GetAttribute("nazwaProduktu") ?? string.Empty,
            RodzajPreparatu = reader.GetAttribute("rodzajPreparatu") ?? string.Empty,
            NazwaPowszechnieStosowana = reader.GetAttribute("nazwaPowszechnieStosowana") ?? string.Empty,
            NazwaPoprzedniaProduktu = reader.GetAttribute("nazwaPoprzedniaProduktu") ?? string.Empty,
            Moc = reader.GetAttribute("moc") ?? string.Empty,
            NazwaPostaciFarmaceutycznej = reader.GetAttribute("nazwaPostaciFarmaceutycznej") ?? string.Empty,
            PodmiotOdpowiedzialny = reader.GetAttribute("podmiotOdpowiedzialny") ?? string.Empty,
            TypProcedury = reader.GetAttribute("typProcedury") ?? string.Empty,
            NumerPozwolenia = reader.GetAttribute("numerPozwolenia") ?? string.Empty,
            WaznoscPozwolenia = reader.GetAttribute("waznoscPozwolenia") ?? string.Empty,
            PodstawaPrawna = reader.GetAttribute("podstawaPrawna") ?? string.Empty,
            ZakazStosowaniaUZwierzat = reader.GetAttribute("zakazStosowaniaUZwierzat") ?? string.Empty,
            Ulotka = reader.GetAttribute("ulotka") ?? string.Empty,
            Charakterystyka = reader.GetAttribute("charakterystyka") ?? string.Empty,
            EtykietoUlotka = reader.GetAttribute("etykietoUlotka") ?? string.Empty,
            UlotkaImportRownolegly = reader.GetAttribute("ulotkaImportRownolegly") ?? string.Empty,
            EtykietoUlotkaImportRownolegly = reader.GetAttribute("etykietoUlotkaImportRownolegly") ?? string.Empty,
            OznaczenieOpakowanImportRownolegly = reader.GetAttribute("oznaczenieOpakowanImportRownolegly") ?? string.Empty,
            Status = reader.GetAttribute("status") ?? string.Empty,
        };

        if (reader.IsEmptyElement)
            return product;

        var substancjeCzynne = new List<string>();
        var kodyATC = new List<string>();
        var drogiPodania = new List<string>();
        var opakowania = new List<string>();

        var subtree = reader.ReadSubtree();
        subtree.Read(); // move into the produktLeczniczy element

        while (subtree.Read())
        {
            if (subtree.NodeType != XmlNodeType.Element)
                continue;

            switch (subtree.LocalName)
            {
                case "substancjaCzynna":
                    var nazwa = subtree.GetAttribute("nazwaSubstancji");
                    if (!string.IsNullOrEmpty(nazwa))
                        substancjeCzynne.Add(nazwa);
                    break;

                case "kodATC":
                    if (!subtree.IsEmptyElement)
                    {
                        subtree.Read(); // move to text content
                        if (subtree.NodeType == XmlNodeType.Text)
                        {
                            var code = subtree.Value;
                            if (!string.IsNullOrEmpty(code))
                                kodyATC.Add(code);
                        }
                    }
                    break;

                case "drogaPodania":
                    var droga = subtree.GetAttribute("drogaPodaniaNazwa");
                    if (!string.IsNullOrEmpty(droga))
                        drogiPodania.Add(droga);
                    break;

                case "opakowanie":
                    var gtin = subtree.GetAttribute("kodGTIN") ?? string.Empty;
                    var kategoria = subtree.GetAttribute("kategoriaDostepnosci") ?? string.Empty;
                    var opakownieId = subtree.GetAttribute("id") ?? string.Empty;
                    opakowania.Add($"{gtin}|{kategoria}|{opakownieId}");
                    break;
            }
        }
        subtree.Close();

        return product with
        {
            SubstancjeCzynne = substancjeCzynne,
            KodyATC = kodyATC,
            DrogiPodania = drogiPodania,
            Opakowania = opakowania,
        };
    }
}
