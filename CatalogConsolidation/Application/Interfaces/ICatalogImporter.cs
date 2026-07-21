namespace CatalogConsolidation.Application.Interfaces;

public interface ICatalogImporter
{
    Task ImportAsync(string filePath, CancellationToken cancellationToken = default);
}
