using CatalogConsolidation.Application.Interfaces;
using CatalogConsolidation.Domain.Entities;
using CatalogConsolidation.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace CatalogConsolidation.Infrastructure.Repositories;

public class SellerProductRepository(CatalogContext context) : ISellerProductRepository
{
    //proteção adicional, o banco já garante UNIQUE(SellerName, ProductId)
    public async Task<bool> ExistsAsync(string sellerName, int productId, CancellationToken cancellationToken = default)
    {
        return await context.SellerProducts.AnyAsync(x => x.SellerName == sellerName && x.ProductId == productId, cancellationToken);
    }

    public async Task AddAsync(SellerProduct sellerProduct, CancellationToken cancellationToken = default)
    {
        await context.SellerProducts.AddAsync(sellerProduct, cancellationToken);
    }
}
