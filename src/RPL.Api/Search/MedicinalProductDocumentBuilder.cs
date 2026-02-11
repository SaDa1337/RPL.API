using System.Text.Json;
using Lucene.Net.Documents;
using RPL.Api.Models;
using static RPL.Api.Search.MedicinalProductIndexConstants.Fields;

namespace RPL.Api.Search;

public static class MedicinalProductDocumentBuilder
{
    public static Document CreateDocument(ProduktLeczniczy product)
    {
        var substancjeText = string.Join("; ", product.SubstancjeCzynne);

        var allSearchable = string.Join(" ",
            product.NazwaProduktu,
            product.NazwaPowszechnieStosowana,
            product.NazwaPoprzedniaProduktu,
            product.NazwaPostaciFarmaceutycznej,
            product.PodmiotOdpowiedzialny,
            substancjeText);

        var jsonData = JsonSerializer.Serialize(product);

        return new Document
        {
            new StringField(Id, product.Id, Field.Store.YES),
            new TextField(NazwaProduktu, product.NazwaProduktu, Field.Store.YES),
            new TextField(NazwaPowszechnieStosowana, product.NazwaPowszechnieStosowana, Field.Store.YES),
            new TextField(NazwaPoprzedniaProduktu, product.NazwaPoprzedniaProduktu, Field.Store.YES),
            new TextField(NazwaPostaciFarmaceutycznej, product.NazwaPostaciFarmaceutycznej, Field.Store.YES),
            new TextField(PodmiotOdpowiedzialny, product.PodmiotOdpowiedzialny, Field.Store.YES),
            new TextField(SubstancjeCzynne, substancjeText, Field.Store.YES),
            new TextField(AllSearchable, allSearchable, Field.Store.NO),
            new StoredField(JsonData, jsonData),
        };
    }
}
