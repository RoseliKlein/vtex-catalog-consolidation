using CatalogConsolidation.Domain.Entities;

namespace CatalogConsolidation.Application.Interfaces;

public interface ISellerProductRepository
{
    Task<bool> ExistsAsync(string sellerName, int productId, CancellationToken cancellationToken = default);
    Task AddAsync(SellerProduct sellerProduct, CancellationToken cancellationToken = default);
}
