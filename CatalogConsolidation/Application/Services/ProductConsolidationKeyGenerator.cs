namespace CatalogConsolidation.Application.Services;

public class ProductConsolidationKeyGenerator
{
    public string Generate(string name, string? brand, string? category)
    {
        //somente para backfill
        //var normalizedName = TextNormalizer.Normalize(name);
        //var normalizedBrand = TextNormalizer.Normalize(brand);
        //var normalizedCategory = TextNormalizer.Normalize(category);
        //return string.Join("|", normalizedName, normalizedBrand, normalizedCategory);

        return string.Join("|", name, brand ?? string.Empty, category ?? string.Empty);
    }
}