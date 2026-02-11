using RPL.Api.Models;

namespace RPL.Api.Xml;

public interface IXmlParser
{
    IEnumerable<ProduktLeczniczy> Parse(Stream xmlStream);
}
