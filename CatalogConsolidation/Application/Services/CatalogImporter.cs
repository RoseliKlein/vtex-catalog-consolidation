using CatalogConsolidation.Application.Interfaces;
using CatalogConsolidation.Application.Models;

namespace CatalogConsolidation.Application.Services;

public class CatalogImporter(IJsonReader jsonReader, IProductNormalizer normalizer, ProductConsolidationKeyGenerator keyGenerator, ICatalogService catalogService) : ICatalogImporter
{
    public async Task ImportAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var entries = await jsonReader.ReadAsync(filePath, cancellationToken);

        foreach (var entry in entries)
        {
            var normalized = normalizer.Normalize(entry);

            var consolidationKey = keyGenerator.Generate(normalized.Name, normalized.Brand, normalized.Category);

            var product = new NormalizedProduct
            {
                SellerProductId = entry.Id,
                SellerName = entry.SellerName,
                Name = entry.Name,
                Brand = entry.Brand,
                Category = entry.Category,
                ConsolidationKey = consolidationKey
            };

            await catalogService.ConsolidateAsync(product, cancellationToken);
        }
    }
}
