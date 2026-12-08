namespace ShopApp.Core.Constants;

public static class Messages
{
    // Id və tapılmadı
    public const string IdNotNumber = "Id düzgün formatda deyil. Yalnız rəqəm daxil edin.";
    public const string IdNotPositive = "Id 1-dən kiçik ola bilməz.";
    public const string NumberTooLarge = "Daxil etdiyiniz ədəd çox böyükdür.";
    public const string CategoryNotFound = "{0} nömrəli kateqoriya tapılmadı.";
    public const string ProductNotFound = "{0} nömrəli məhsul tapılmadı.";
    public const string IdLimitReached = "Id limiti dolub, yeni obyekt yaratmaq mümkün deyil.";

    // Boş giriş və menyu
    public const string EmptyInput = "Boş giriş qəbul edilmir. Zəhmət olmasa dəyər daxil edin.";
    public const string EmptySearch = "Axtarış mətni boş ola bilməz.";
    public const string InputClosed = "Giriş mənbəyi bağlanıb. Proqram dayandırılır.";
    public const string MenuNotNumber = "Seçim yalnız rəqəm ola bilər.";
    public const string InvalidMenuChoice = "Yanlış seçim. 0 ilə 15 arasında rəqəm daxil edin.";

    // Ad
    public const string NameEmpty = "Ad boş ola bilməz.";
    public const string NameTooShort = "Ad ən azı {0} simvol olmalıdır.";
    public const string CategoryNameTooLong = "Kateqoriya adı {0} simvoldan uzun ola bilməz.";
    public const string ProductNameTooLong = "Məhsul adı {0} simvoldan uzun ola bilməz.";
    public const string NameDigitsOnly = "Ad yalnız rəqəmlərdən ibarət ola bilməz. Ən azı bir hərf olmalıdır.";
    public const string NameInvalidChars = "Ad yolverilməz simvollar ehtiva edir.";
    public const string CategoryNameExists = "\"{0}\" adlı kateqoriya artıq mövcuddur (Id: {1}).";

    // Say
    public const string CountNotInteger = "Say yalnız tam ədəd ola bilər (məsələn: 25).";
    public const string CountNegative = "Say mənfi ola bilməz.";
    public const string CountTooLarge = "Say {0}-dən çox ola bilməz.";

    // Qiymət
    public const string PriceInvalidFormat = "Qiymət düzgün formatda deyil. Nümunə: 1245.24 və ya 1245,24";
    public const string PriceSeparators = "Qiymətdə minlik ayırıcı və ya boşluq istifadə etməyin. Nümunə: 1245.24";
    public const string PriceTooLow = "Qiymət {0}-dən az ola bilməz.";
    public const string PriceTooHigh = "Qiymət {0}-dən çox ola bilməz.";
    public const string PriceTooManyDecimals = "Qiymətdə onluq hissədə ən çox 2 rəqəm ola bilər.";

    // Silmə
    public const string CategoryHasProducts = "Diqqət! Bu kateqoriyada məhsullar var, silmək olmaz. Əvvəlcə məhsulları silin və ya başqa kateqoriyaya keçirin.";
    public const string DeleteConfirm = "{0} (Id: {1}) silinəcək. Əminsiniz? (B - bəli, X - xeyr): ";
    public const string DeleteCancelled = "Silmə əməliyyatı ləğv edildi.";

    // Yeniləmə və yaratma
    public const string UpdateCategoryMissing = "Seçilən kateqoriya tapılmadı. Yeniləmə ləğv edildi, köhnə məlumatlar dəyişmədi.";
    public const string NoChanges = "Heç bir dəyişiklik edilmədi.";
    public const string NoCategoryForProduct = "Məhsul yaratmaq üçün əvvəlcə kateqoriya yaradın.";

    // Boş siyahı və nəticə tapılmadı
    public const string NoCategories = "Hələ heç bir kateqoriya yoxdur.";
    public const string NoProducts = "Hələ heç bir məhsul yoxdur.";
    public const string SearchNoResults = "\"{0}\" üzrə heç bir nəticə tapılmadı.";
    public const string FilterCategoryNotFound = "\"{0}\" adlı kateqoriya tapılmadı.";
    public const string FilterNoProducts = "Bu kateqoriyada məhsul yoxdur.";

    // Sistem
    public const string UnexpectedError = "Gözlənilməz xəta baş verdi. Zəhmət olmasa yenidən cəhd edin.";

    // Uğur mesajları
    public const string CategoryCreated = "Kateqoriya yaradıldı (Id: {0}).";
    public const string CategoryUpdated = "Kateqoriya yeniləndi.";
    public const string CategoryDeleted = "Kateqoriya silindi.";
    public const string ProductCreated = "Məhsul yaradıldı (Id: {0}).";
    public const string ProductUpdated = "Məhsul yeniləndi.";
    public const string ProductDeleted = "Məhsul silindi.";
}