using CatalogConsolidation.Application.Models;

namespace CatalogConsolidation.Application.Interfaces;

public interface IProductNormalizer
{
    ProductEntry Normalize(ProductEntry product);
}
