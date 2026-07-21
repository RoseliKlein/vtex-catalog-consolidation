using CatalogConsolidation.Application.Models;

namespace CatalogConsolidation.Application.Interfaces;

public interface IJsonReader
{
    Task<IReadOnlyCollection<ProductEntry>> ReadAsync(string filePath, CancellationToken cancellationToken = default);
}
