namespace ShopApp.Core.Constants;

public static class Messages
{
    // Id, rəqəm və tapılmadı
    public const string IdNotNumber = "Id düzgün formatda deyil. Yalnız rəqəm daxil edin.";
    public const string IdNotPositive = "Id müsbət tam ədəd olmalıdır (1, 2, 3...).";
    public const string NumberTooLarge = "Daxil etdiyiniz ədəd çox böyükdür.";
    public const string NumberExtraZeros = "Rəqəmin əvvəlində artıq sıfır ola bilməz (məsələn: 007, 00, -0 qəbul edilmir).";
    public const string CategoryNotFound = "{0} nömrəli kateqoriya tapılmadı.";
    public const string ProductNotFound = "{0} nömrəli məhsul tapılmadı.";
    public const string IdLimitReached = "Id limiti dolub, yeni obyekt yaratmaq mümkün deyil.";

    // Boş giriş, cəhdlər və menyu
    public const string EmptyInput = "Boş giriş qəbul edilmir. Zəhmət olmasa dəyər daxil edin.";
    public const string InputNull = "Giriş boşdur. Zəhmət olmasa dəyər daxil edin.";
    public const string EmptySearch = "Axtarış mətni boş ola bilməz.";
    public const string EmptyFilter = "Kateqoriya adı boş ola bilməz.";
    public const string SearchTooLong = "Axtarış mətni {0} simvoldan uzun ola bilməz.";
    public const string AttemptsLeft = "Qalan cəhd sayı: {0}";
    public const string AttemptsExceeded = "{0} dəfə səhv giriş edildi. Əməliyyat ləğv olundu.";
    public const string InputClosed = "Giriş mənbəyi bağlanıb. Proqram dayandırılır.";
    public const string CtrlCInfo = "Proqramdan çıxmaq üçün əsas menyuda 0 seçin.";
    public const string MenuNotNumber = "Seçim yalnız rəqəm ola bilər.";
    public const string InvalidMenuChoice = "Yanlış seçim. 0 ilə 15 arasında rəqəm daxil edin.";

    // Ad
    public const string NameEmpty = "Ad boş ola bilməz.";
    public const string NameTooFewLetters = "Ad ən azı {0} hərf ehtiva etməlidir (yalnız rəqəm və ya simvoldan ibarət ola bilməz).";
    public const string CategoryNameTooLong = "Kateqoriya adı {0} simvoldan uzun ola bilməz.";
    public const string ProductNameTooLong = "Məhsul adı {0} simvoldan uzun ola bilməz.";
    public const string NameInvalidChars = "Ad yolverilməz simvollar ehtiva edir.";
    public const string CategoryNameExists = "\"{0}\" adlı kateqoriya artıq mövcuddur (Id: {1}).";
    public const string ProductNameExists = "\"{0}\" adlı məhsul artıq mövcuddur (Id: {1}).";

    // Say
    public const string CountNotInteger = "Say yalnız tam ədəd ola bilər (məsələn: 25).";
    public const string CountNegative = "Say mənfi ola bilməz.";
    public const string CountTooLarge = "Say {0}-dən çox ola bilməz.";

    // Qiymət
    public const string PriceInvalidFormat = "Qiymət düzgün formatda deyil. Nümunə: 1245.24 və ya 1245,24";
    public const string PriceSeparators = "Qiymətdə minlik ayırıcı və ya boşluq istifadə etməyin. Nümunə: 1245.24";
    public const string PriceTooLow = "Qiymət ən azı {0} olmalıdır (sıfır və ya mənfi ola bilməz).";
    public const string PriceTooHigh = "Qiymət {0}-dən çox ola bilməz.";
    public const string PriceTooManyDecimals = "Qiymətdə onluq hissədə ən çox 2 rəqəm ola bilər.";

    // Silmə
    public const string CategoryHasProducts = "Diqqət! Bu kateqoriyada məhsullar var, silmək olmaz. Əvvəlcə məhsulları silin və ya başqa kateqoriyaya keçirin.";
    public const string DeleteConfirm = "{0} (Id: {1}) silinəcək. Əminsiniz? (bəli/b - sil, başqa cavab - ləğv): ";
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