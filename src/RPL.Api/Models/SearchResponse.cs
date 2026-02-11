namespace RPL.Api.Models;

public record SearchResponse
{
    public required ProduktLeczniczy Product { get; init; }
    public float Score { get; init; }
}
