using System.Globalization;
using System.Text;

namespace CatalogConsolidation.Utils;

public class TextNormalizer
{
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var normalized = value.Trim().ToLowerInvariant();

        normalized = RemoveDiacritics(normalized);
        normalized = NormalizeQuotes(normalized);
        normalized = NormalizeWhitespace(normalized);

        return normalized;
    }

    private static string RemoveDiacritics(string value)
    {
        var normalizedString = value.Normalize(NormalizationForm.FormD);

        var stringBuilder = new StringBuilder();

        foreach (var character in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(character);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                stringBuilder.Append(character);
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }

    private static string NormalizeQuotes(string value)
    {
        return value.Replace("''", "\"").Replace("“", "\"").Replace("”", "\"").Replace("„", "\"").Replace("‟", "\"");
    }

    private static string NormalizeWhitespace(string value)
    {
        return string.Join(" ", value.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries));
    }
}
