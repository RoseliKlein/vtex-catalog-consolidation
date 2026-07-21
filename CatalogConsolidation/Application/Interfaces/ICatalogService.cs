using CatalogConsolidation.Application.Models;

namespace CatalogConsolidation.Application.Interfaces;

public interface ICatalogService
{
    Task ConsolidateAsync(NormalizedProduct product, CancellationToken cancellationToken = default);
}
