namespace CatalogConsolidation.Application.Models;

public class NormalizedProduct
{
    public string SellerProductId { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Category { get; set; }
    public string ConsolidationKey { get; set; } = string.Empty;
}
