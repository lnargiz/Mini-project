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

    // Bir sualda səhv giriş üçün cəhd sayı
    public const int MaxAttempts = 3;

    // Əsas menyuda ardıcıl neçə dəfə null gəlsə proqram bağlanır
    public const int MaxMenuNullInputs = 3;

    public const int MenuMaxChoice = 15;
}