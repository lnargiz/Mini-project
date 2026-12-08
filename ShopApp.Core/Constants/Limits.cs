namespace ShopApp.Core.Constants;

public static class Limits
{
    public const int NameMinLetters = 2;
    public const int CategoryNameMaxLength = 50;
    public const int ProductNameMaxLength = 100;

    public const int CountMin = 0;
    public const int CountMax = 1000;

    public const decimal PriceMin = 0.10m;
    public const decimal PriceMax = 999999.99m;
    public const int PriceMaxDecimalPlaces = 2;
}