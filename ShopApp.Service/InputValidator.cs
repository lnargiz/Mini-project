using System.Globalization;
using ShopApp.Core.Constants;
using ShopApp.Core.Exceptions;
using ShopApp.Core.Extensions;

namespace ShopApp.Service;

public static class InputValidator
{
    public static string ValidateName(string? name, int maxLength, string tooLongMessage)
    {
        var clean = name.NormalizeName();

        if (clean.Length == 0)
        {
            throw new InvalidInputException(Messages.NameEmpty);
        }

        if (clean.Length > maxLength)
        {
            throw new InvalidInputException(string.Format(tooLongMessage, maxLength));
        }

        if (clean.Any(char.IsControl))
        {
            throw new InvalidInputException(Messages.NameInvalidChars);
        }

        if (clean.Count(char.IsLetter) < Limits.NameMinLetters)
        {
            throw new InvalidInputException(string.Format(Messages.NameTooFewLetters, Limits.NameMinLetters));
        }

        return clean;
    }

    // Axtarış və filtr mətni: boş ola bilməz, ad limitini keçə bilməz
    public static string ValidateSearchText(string? text, int maxLength, string tooLongMessage, string emptyMessage)
    {
        var clean = text.NormalizeName();

        if (clean.Length == 0)
        {
            throw new InvalidInputException(emptyMessage);
        }

        if (clean.Length > maxLength)
        {
            throw new InvalidInputException(string.Format(tooLongMessage, maxLength));
        }

        return clean;
    }

    public static void ValidateCount(int count)
    {
        if (count < Limits.CountMin)
        {
            throw new InvalidInputException(Messages.CountNegative);
        }

        if (count > Limits.CountMax)
        {
            throw new InvalidInputException(string.Format(Messages.CountTooLarge, Limits.CountMax));
        }
    }

    public static void ValidatePrice(decimal price)
    {
        if (price < Limits.PriceMin)
        {
            throw new InvalidInputException(
                string.Format(CultureInfo.InvariantCulture, Messages.PriceTooLow, Limits.PriceMin));
        }

        if (price > Limits.PriceMax)
        {
            throw new InvalidInputException(
                string.Format(CultureInfo.InvariantCulture, Messages.PriceTooHigh, Limits.PriceMax));
        }

        if (decimal.Round(price, Limits.PriceMaxDecimalPlaces) != price)
        {
            throw new InvalidInputException(Messages.PriceTooManyDecimals);
        }
    }
}