namespace CatalogConsolidation.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Category { get; set; }
    public string ConsolidationKey { get; set; } = string.Empty;
    public ICollection<SellerProduct> SellerProducts { get; set; } = [];
}
