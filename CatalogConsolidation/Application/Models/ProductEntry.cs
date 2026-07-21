namespace CatalogConsolidation.Application.Models;

public class ProductEntry
{
    public string Id { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Category { get; set; }
}
