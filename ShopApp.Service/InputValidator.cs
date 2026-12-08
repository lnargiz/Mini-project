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

        if (clean.Length < Limits.NameMinLength)
        {
            throw new InvalidInputException(string.Format(Messages.NameTooShort, Limits.NameMinLength));
        }

        if (clean.Length > maxLength)
        {
            throw new InvalidInputException(string.Format(tooLongMessage, maxLength));
        }

        if (clean.Any(char.IsControl))
        {
            throw new InvalidInputException(Messages.NameInvalidChars);
        }

        if (!clean.Any(char.IsLetter))
        {
            throw new InvalidInputException(Messages.NameDigitsOnly);
        }

        return clean;
    }

    public static string ValidateSearchText(string? text)
    {
        var clean = text.NormalizeName();

        if (clean.Length == 0)
        {
            throw new InvalidInputException(Messages.EmptySearch);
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