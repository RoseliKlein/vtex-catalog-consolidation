using CatalogConsolidation.Application.Interfaces;
using CatalogConsolidation.Application.Models;
using CatalogConsolidation.Domain.Entities;
using CatalogConsolidation.Infrastructure.Database;

namespace CatalogConsolidation.Application.Services;

public class CatalogService(CatalogContext context, IProductRepository productRepository, ISellerProductRepository sellerProductRepository) : ICatalogService
{
    public async Task ConsolidateAsync(NormalizedProduct product, CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {

            var existingProduct = await productRepository.GetByConsolidationKeyAsync(product.ConsolidationKey, cancellationToken);

            if (existingProduct is null)
            {
                existingProduct = new Product
                {
                    Name = product.Name,
                    Brand = product.Brand,
                    Category = product.Category,
                    ConsolidationKey = product.ConsolidationKey
                };

                await productRepository.AddAsync(existingProduct, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }

            var sellerProductExists = await sellerProductRepository.ExistsAsync(product.SellerName, existingProduct.Id, cancellationToken);

            if (!sellerProductExists)
            {
                var sellerProduct = new SellerProduct
                {
                    SellerName = product.SellerName,
                    ProductId = existingProduct.Id,
                    SellerProductId = product.SellerProductId
                };

                await sellerProductRepository.AddAsync(sellerProduct, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
