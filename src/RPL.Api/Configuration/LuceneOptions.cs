namespace RPL.Api.Configuration;

public class LuceneOptions
{
    public const string SectionName = "Lucene";

    public string IndexPath { get; set; } = "App_Data/MedicinalProductIndex";
    public int DefaultPageSize { get; set; } = 25;
    public int MaxPageSize { get; set; } = 100;
}
