namespace ShopApp.Core.Extensions;

public static class StringExtensions
{
    // null olarsa boş mətn qaytarır, başdakı və sondakı boşluqları silir
    public static string NormalizeName(this string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    public static bool ContainsIgnoreCase(this string source, string value)
    {
        return source.Contains(value, StringComparison.OrdinalIgnoreCase);
    }

    public static bool EqualsIgnoreCase(this string source, string value)
    {
        return string.Equals(source, value, StringComparison.OrdinalIgnoreCase);
    }
}