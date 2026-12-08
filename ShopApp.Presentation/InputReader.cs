using System.Globalization;
using System.Text.RegularExpressions;
using ShopApp.Core.Constants;
using ShopApp.Core.Exceptions;
using ShopApp.Presentation.Extensions;

namespace ShopApp.Presentation;

public static class InputReader
{
    public const string ExitCommand = "exit";

    private static readonly Regex IntegerPattern = new("^-?[0-9]+$");
    private static readonly Regex PricePattern = new("^-?[0-9]+(\\.[0-9]+)?$");

    // Giriş axını bağlanıbsa (Ctrl+D / Ctrl+Z) true olur
    public static bool IsClosed { get; private set; }

    public static string ReadText(string prompt)
    {
        Console.Write(prompt);

        string? line;
        try
        {
            line = Console.ReadLine();
        }
        catch (IOException)
        {
            line = null;
        }

        if (line == null)
        {
            IsClosed = true;
            return string.Empty;
        }

        return line.Trim();
    }

    // Sualı verir. process xəta atarsa, xətanı göstərib sualı TƏKRAR verir.
    // "exit" yazılarsa (və ya giriş bağlanarsa) əsas menyuya qayıtmaq üçün ExitRequestedException atır.
    public static T Ask<T>(string prompt, Func<string, T> process)
    {
        while (true)
        {
            var text = ReadText(prompt);

            if (IsClosed || text.Equals(ExitCommand, StringComparison.OrdinalIgnoreCase))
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
    }

    public static void WaitForEnter()
    {
        ReadText(Texts.PressEnter);
    }

    public static int ReadMenuChoice()
    {
        var text = ReadText(Texts.EnterChoice);

        if (text.Length == 0)
        {
            throw new InvalidInputException(Messages.EmptyInput);
        }

        if (!IntegerPattern.IsMatch(text))
        {
            throw new InvalidInputException(Messages.MenuNotNumber);
        }

        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var choice)
            || choice < 0 || choice > 15)
        {
            throw new InvalidInputException(Messages.InvalidMenuChoice);
        }

        return choice;
    }

    public static bool Confirm(string prompt)
    {
        var text = ReadText(prompt);
        return text.Equals("b", StringComparison.OrdinalIgnoreCase)
            || text.Equals("bəli", StringComparison.OrdinalIgnoreCase);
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

    // Vergül də, nöqtə də qəbul olunur; minlik ayırıcı və boşluq rədd edilir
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

        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
        {
            throw new InvalidInputException(Messages.NumberTooLarge);
        }

        return value;
    }
}

// İstifadəçi "exit" yazanda əsas menyuya qayıtmaq üçün istifadə olunur (xəta deyil)
public class ExitRequestedException : Exception
{
}