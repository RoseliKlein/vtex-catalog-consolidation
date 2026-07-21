using CatalogConsolidation.Domain.Entities;

namespace CatalogConsolidation.Application.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByConsolidationKeyAsync(string consolidationKey, CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
}
