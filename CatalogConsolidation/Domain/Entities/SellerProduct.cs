namespace CatalogConsolidation.Domain.Entities;

public class SellerProduct
{
    public int Id { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string SellerProductId { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;
}
