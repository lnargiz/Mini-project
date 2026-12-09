namespace ShopApp.Presentation;

public static class Texts
{
    public const string EnterChoice = "Seçiminiz: ";
    public const string PressEnter = "\nDavam etmək üçün Enter basın...";
    public const string Goodbye = "Proqram bağlandı.";
    public const string UpdateHint = "Dəyişmək istəmədiyiniz sahəni boş buraxın.";
    public const string ExitHint = "Əsas menyuya qayıtmaq üçün 0 yazın (axtarış, filtr və say sahələrində isə exit yazın).";

    public const string EnterCategoryName = "Kateqoriya adı: ";
    public const string EnterCategoryId = "Kateqoriya Id: ";
    public const string EnterNewCategoryName = "Yeni ad (boş buraxsanız dəyişməz): ";
    public const string EnterSearchText = "Axtarış mətni (menyuya qayıtmaq üçün exit): ";

    public const string EnterProductName = "Məhsul adı: ";
    public const string EnterProductId = "Məhsul Id: ";
    public const string EnterCount = "Say (menyuya qayıtmaq üçün exit): ";
    public const string EnterPrice = "Qiymət (məsələn 1245.24): ";
    public const string EnterProductCategoryId = "Kateqoriya Id: ";
    public const string EnterNewProductName = "Yeni ad (boş buraxsanız dəyişməz): ";
    public const string EnterNewCount = "Yeni say (boş buraxsanız dəyişməz, menyu üçün exit): ";
    public const string EnterNewPrice = "Yeni qiymət (boş buraxsanız dəyişməz): ";
    public const string EnterNewProductCategoryId = "Yeni kateqoriya Id (boş buraxsanız dəyişməz): ";
    public const string EnterFilterCategoryName = "Kateqoriya adı (tam uyğunluq, menyu üçün exit): ";

    public static void PrintMenu()
    {
        Console.WriteLine("===== SHOP APPLICATION =====");
        Console.WriteLine("--- Kateqoriya ---");
        Console.WriteLine("1.  Kateqoriya yarat");
        Console.WriteLine("2.  Kateqoriyanı yenilə");
        Console.WriteLine("3.  Kateqoriyanı Id ilə sil");
        Console.WriteLine("4.  Kateqoriyanı Id ilə göstər");
        Console.WriteLine("5.  Kateqoriyaları ada görə sırala");
        Console.WriteLine("6.  Kateqoriyaları ada görə axtar");
        Console.WriteLine("7.  Bütün kateqoriyaları göstər");
        Console.WriteLine("--- Məhsul ---");
        Console.WriteLine("8.  Məhsul yarat");
        Console.WriteLine("9.  Məhsulu yenilə");
        Console.WriteLine("10. Məhsulu Id ilə sil");
        Console.WriteLine("11. Məhsulu Id ilə göstər");
        Console.WriteLine("12. Məhsulları ada görə axtar");
        Console.WriteLine("13. Məhsulları kateqoriya adına görə filtrlə");
        Console.WriteLine("14. Məhsulları qiymətə görə sırala");
        Console.WriteLine("15. Bütün məhsulları göstər");
        Console.WriteLine("0.  Çıxış");
        Console.WriteLine("============================");
    }
}