namespace RPL.Api.Models;

public record ProduktLeczniczy
{
    public string Id { get; init; } = string.Empty;
    public string NazwaProduktu { get; init; } = string.Empty;
    public string RodzajPreparatu { get; init; } = string.Empty;
    public string NazwaPowszechnieStosowana { get; init; } = string.Empty;
    public string NazwaPoprzedniaProduktu { get; init; } = string.Empty;
    public string Moc { get; init; } = string.Empty;
    public string NazwaPostaciFarmaceutycznej { get; init; } = string.Empty;
    public string PodmiotOdpowiedzialny { get; init; } = string.Empty;
    public string TypProcedury { get; init; } = string.Empty;
    public string NumerPozwolenia { get; init; } = string.Empty;
    public string WaznoscPozwolenia { get; init; } = string.Empty;
    public string PodstawaPrawna { get; init; } = string.Empty;
    public string ZakazStosowaniaUZwierzat { get; init; } = string.Empty;
    public string Ulotka { get; init; } = string.Empty;
    public string Charakterystyka { get; init; } = string.Empty;
    public string EtykietoUlotka { get; init; } = string.Empty;
    public string UlotkaImportRownolegly { get; init; } = string.Empty;
    public string EtykietoUlotkaImportRownolegly { get; init; } = string.Empty;
    public string OznaczenieOpakowanImportRownolegly { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public List<string> SubstancjeCzynne { get; init; } = [];
    public List<string> KodyATC { get; init; } = [];
    public List<string> DrogiPodania { get; init; } = [];
    public List<string> Opakowania { get; init; } = [];
}
