using CatalogConsolidation.Application.Interfaces;
using CatalogConsolidation.Application.Models;
using CatalogConsolidation.Utils;

namespace CatalogConsolidation.Application.Services;

public class ProductNormalizer : IProductNormalizer
{
    public ProductEntry Normalize(ProductEntry product)
    {
        return new ProductEntry
        {
            Name = TextNormalizer.Normalize(product.Name),
            Brand = TextNormalizer.Normalize(product.Brand),
            Category = TextNormalizer.Normalize(product.Category)
        };
    }
}
