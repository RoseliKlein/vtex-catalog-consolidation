using CatalogConsolidation.Application.Interfaces;
using CatalogConsolidation.Domain.Entities;
using CatalogConsolidation.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace CatalogConsolidation.Infrastructure.Repositories;

public class ProductRepository(CatalogContext context) : IProductRepository
{
    public async Task<Product?> GetByConsolidationKeyAsync(string consolidationKey, CancellationToken cancellationToken = default)
    {
        return await context.Products.FirstOrDefaultAsync(x => x.ConsolidationKey == consolidationKey, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await context.Products.AddAsync(product, cancellationToken);
    }
}
