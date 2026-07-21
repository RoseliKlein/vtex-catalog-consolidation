using CatalogConsolidation.Application.Interfaces;
using CatalogConsolidation.Application.Models;
using System.Text.Json;

namespace CatalogConsolidation.Application.Services;

public class JsonReader : IJsonReader
{
    private readonly JsonSerializerOptions _jsonOptions;

    public JsonReader()
    {
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public async Task<IReadOnlyCollection<ProductEntry>> ReadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Product entry file was not found.", filePath);

        await using var stream = File.OpenRead(filePath);
        var products = await JsonSerializer.DeserializeAsync<List<ProductEntry>>(stream, _jsonOptions, cancellationToken);
        return products ?? [];
    }
}
