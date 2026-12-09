using System.Globalization;
using System.Text.RegularExpressions;
using ShopApp.Core.Constants;
using ShopApp.Core.Exceptions;
using ShopApp.Core.Extensions;
using ShopApp.Presentation.Extensions;

namespace ShopApp.Presentation;

public static class InputReader
{
    // Əksər suallarda çıxış "0" ilə; axtarış, filtr və say sahələrində "exit" ilə
    public const string ZeroExit = "0";
    public const string WordExit = "exit";

    private static readonly Regex IntegerPattern = new("^-?[0-9]+$");
    private static readonly Regex PricePattern = new("^-?[0-9]+(\\.[0-9]+)?$");

    // Sətri oxuyur. Giriş bağlanıbsa və ya oxumaq mümkün deyilsə null qaytarır (exception atmır)
    public static string? ReadLine(string prompt)
    {
        try
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }
        catch (Exception)
        {
            return null;
        }
    }

    // Sualı verir. Səhv girişdə xətanı göstərib sualı təkrar verir (ən çox MaxAttempts dəfə).
    // Cəhdlər bitərsə AttemptsExceededException atır (əməliyyat ləğv olunur).
    // Çıxış əmri yazılarsa əsas menyuya qayıtmaq üçün ExitRequestedException atır.
    public static T Ask<T>(string prompt, Func<string, T> process, string exitCommand = ZeroExit)
    {
        for (var attempt = 1; attempt <= Limits.MaxAttempts; attempt++)
        {
            var line = ReadLine(prompt);

            if (line == null)
            {
                Messages.InputNull.PrintError();
            }
            else
            {
                var text = line.Trim();

                if (string.Equals(text, exitCommand, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ExitRequestedException();
                }

                try
                {
                    return process(text);
                }
                catch (AppException ex)
                {
                    ex.Message.PrintError();
                }
            }

            var attemptsLeft = Limits.MaxAttempts - attempt;
            if (attemptsLeft > 0)
            {
                string.Format(Messages.AttemptsLeft, attemptsLeft).PrintInfo();
            }
        }

        throw new AttemptsExceededException(string.Format(Messages.AttemptsExceeded, Limits.MaxAttempts));
    }

    public static void WaitForEnter()
    {
        ReadLine(Texts.PressEnter);
    }

    // Yalnız dümdüz 0–15 qəbul olunur; "-0", "00", "01" kimi yazılışlar rədd edilir
    public static int ParseMenuChoice(string line)
    {
        var text = line.Trim();

        if (text.Length == 0)
        {
            throw new InvalidInputException(Messages.EmptyInput);
        }

        if (!IntegerPattern.IsMatch(text))
        {
            throw new InvalidInputException(Messages.MenuNotNumber);
        }

        if (HasExtraZeros(text)
            || !int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var choice)
            || choice < 0 || choice > Limits.MenuMaxChoice)
        {
            throw new InvalidInputException(Messages.InvalidMenuChoice);
        }

        return choice;
    }

    // Təsdiq bir dəfə soruşulur: yalnız "bəli" və ya "b" silir, qalan hər cavab ləğv sayılır
    public static bool Confirm(string prompt)
    {
        var line = ReadLine(prompt);

        if (line == null)
        {
            return false;
        }

        var text = line.Trim();

        return text.ToAzLower() is "bəli" or "b"
            || string.Equals(text, "bəli", StringComparison.OrdinalIgnoreCase);
    }

    public static int ParseId(string text)
    {
        var id = ParseInt(text, Messages.IdNotNumber);

        if (id < 1)
        {
            throw new InvalidInputException(Messages.IdNotPositive);
        }

        return id;
    }

    // Aralıq yoxlaması (0-1000) Service-dədir, burada yalnız format yoxlanır
    public static int ParseCount(string text)
    {
        return ParseInt(text, Messages.CountNotInteger);
    }

    // Vergül də, nöqtə də qəbul olunur; minlik ayırıcı, boşluq və artıq sıfır rədd edilir
    public static decimal ParsePrice(string text)
    {
        if (text.Length == 0)
        {
            throw new InvalidInputException(Messages.EmptyInput);
        }

        if (text.Any(char.IsWhiteSpace))
        {
            throw new InvalidInputException(Messages.PriceSeparators);
        }

        var normalized = text.Replace(',', '.');

        if (normalized.Count(c => c == '.') > 1)
        {
            throw new InvalidInputException(Messages.PriceSeparators);
        }

        if (!PricePattern.IsMatch(normalized))
        {
            throw new InvalidInputException(Messages.PriceInvalidFormat);
        }

        var dotIndex = normalized.IndexOf('.');
        var integerPart = dotIndex >= 0 ? normalized[..dotIndex] : normalized;

        if (HasExtraZeros(integerPart))
        {
            throw new InvalidInputException(Messages.NumberExtraZeros);
        }

        if (dotIndex >= 0 && normalized.Length - dotIndex - 1 > Limits.PriceMaxDecimalPlaces)
        {
            throw new InvalidInputException(Messages.PriceTooManyDecimals);
        }

        if (!decimal.TryParse(normalized, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var price))
        {
            throw new InvalidInputException(Messages.NumberTooLarge);
        }

        return price;
    }

    private static int ParseInt(string text, string notIntegerMessage)
    {
        if (text.Length == 0)
        {
            throw new InvalidInputException(Messages.EmptyInput);
        }

        if (!IntegerPattern.IsMatch(text))
        {
            throw new InvalidInputException(notIntegerMessage);
        }

        if (HasExtraZeros(text))
        {
            throw new InvalidInputException(Messages.NumberExtraZeros);
        }

        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
        {
            throw new InvalidInputException(Messages.NumberTooLarge);
        }

        return value;
    }

    // "007", "00", "-0", "-07" kimi yazılışları tapır
    private static bool HasExtraZeros(string text)
    {
        var isNegative = text.StartsWith('-');
        var digits = isNegative ? text[1..] : text;

        return (digits.Length > 1 && digits[0] == '0') || (isNegative && digits == "0");
    }
}

// İstifadəçi çıxış əmri yazanda əsas menyuya qayıtmaq üçün istifadə olunur (xəta deyil)
public class ExitRequestedException : Exception
{
}

// Bir sualda cəhdlər bitəndə əməliyyatı ləğv etmək üçün
public class AttemptsExceededException : AppException
{
    public AttemptsExceededException(string message) : base(message)
    {
    }
}