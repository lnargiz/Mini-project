using System.Text;

namespace ShopApp.Core.Extensions;

public static class StringExtensions
{
    // null olarsa boş mətn qaytarır; baş və sondakı boşluqları silir,
    // ortadakı ardıcıl boşluqları (Tab daxil) bir boşluğa endirir
    public static string NormalizeName(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(value.Length);
        var lastWasSpace = false;

        foreach (var ch in value.Trim())
        {
            if (char.IsWhiteSpace(ch))
            {
                if (!lastWasSpace)
                {
                    builder.Append(' ');
                    lastWasSpace = true;
                }
            }
            else
            {
                builder.Append(ch);
                lastWasSpace = false;
            }
        }

        return builder.ToString();
    }

    // Azərbaycan qaydası: İ -> i, I -> ı
    public static char ToAzLower(this char ch)
    {
        return ch switch
        {
            'İ' => 'i',
            'I' => 'ı',
            _ => char.ToLowerInvariant(ch)
        };
    }

    public static string ToAzLower(this string value)
    {
        var chars = value.ToCharArray();

        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = chars[i].ToAzLower();
        }

        return new string(chars);
    }

    // Böyük/kiçik hərf fərqsiz (Azərbaycan qaydası ilə) "içində var" yoxlaması
    public static bool ContainsIgnoreCase(this string source, string value)
    {
        return source.ToAzLower().Contains(value.ToAzLower(), StringComparison.Ordinal);
    }

    // Böyük/kiçik hərf fərqsiz (Azərbaycan qaydası ilə) bərabərlik
    public static bool EqualsIgnoreCase(this string source, string value)
    {
        return string.Equals(source.ToAzLower(), value.ToAzLower(), StringComparison.Ordinal);
    }
}