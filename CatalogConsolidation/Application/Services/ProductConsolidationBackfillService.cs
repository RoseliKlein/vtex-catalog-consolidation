using CatalogConsolidation.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace CatalogConsolidation.Application.Services;

public class ProductConsolidationBackfillService(CatalogContext context, ProductConsolidationKeyGenerator keyGenerator)
{
    private readonly CatalogContext _context = context;
    private readonly ProductConsolidationKeyGenerator _keyGenerator = keyGenerator;

    //Essa solução é simples e perfeitamente adequada para 975 registros.
    //Não precisamos fazer:
    //bulk insert;
    //paralelismo;
    //processamento distribuído;
    //background job.
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var products = await _context.Products.ToListAsync(cancellationToken);
        var productsWithKeys = products.Select(product => new
        {
            Product = product,
            ConsolidationKey = _keyGenerator.Generate(product.Name, product.Brand, product.Category)
        }).ToList();

        var duplicatedKeys = productsWithKeys.GroupBy(x => x.ConsolidationKey).Where(group => group.Count() > 1).ToList();
        if (duplicatedKeys.Count > 0)
        {
            var duplicatedProducts = duplicatedKeys.SelectMany(group => group).Select(x => new
            {
                x.Product.Id,
                x.Product.Name,
                x.Product.Brand,
                x.Product.Category,
                x.ConsolidationKey
            });

            throw new InvalidOperationException("Duplicate products found during consolidation key generation.");
        }

        foreach (var item in productsWithKeys)
            item.Product.ConsolidationKey = item.ConsolidationKey;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
