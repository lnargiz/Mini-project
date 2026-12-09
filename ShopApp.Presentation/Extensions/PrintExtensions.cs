using System.Globalization;
using ShopApp.Core.Models;

namespace ShopApp.Presentation.Extensions;

public static class PrintExtensions
{
    public static void PrintSuccess(this string message)
    {
        Print(message, ConsoleColor.Green);
    }

    public static void PrintError(this string message)
    {
        Print("Xəta: " + message, ConsoleColor.Red);
    }

    public static void PrintInfo(this string message)
    {
        Print(message, ConsoleColor.Yellow);
    }

    public static string ToPriceString(this decimal price)
    {
        return price.ToString("0.00", CultureInfo.InvariantCulture);
    }

    public static string ToDateString(this DateTime date)
    {
        return date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
    }

    public static string ToDisplayString(this Category category)
    {
        return $"Id: {category.Id} | {category.Name} | Yaradılma tarixi: {category.CreatedDate.ToDateString()}";
    }

    public static string ToDisplayString(this Product product)
    {
        return $"Id: {product.Id} | {product.Name} | Say: {product.Count} | Qiymət: {product.Price.ToPriceString()} | " +
               $"Kateqoriya: {product.Category.Name} (Id: {product.Category.Id}) | Yaradılma tarixi: {product.CreatedDate.ToDateString()}";
    }

    public static void PrintList(this IEnumerable<Category> categories)
    {
        foreach (var category in categories)
        {
            Console.WriteLine(category.ToDisplayString());
        }
    }

    public static void PrintList(this IEnumerable<Product> products)
    {
        foreach (var product in products)
        {
            Console.WriteLine(product.ToDisplayString());
        }
    }

    public static void ClearScreen()
    {
        try
        {
            Console.Clear();
        }
        catch (Exception)
        {
            // Çıxış yönləndirilibsə, ekranı təmizləmək mümkün deyil, keçirik
        }
    }

    // Rəng dəyişmək bəzi terminallarda mümkün olmaya bilər, bu halda rəngsiz yazırıq
    private static void Print(string message, ConsoleColor color)
    {
        try
        {
            Console.ForegroundColor = color;
        }
        catch (Exception)
        {
        }

        try
        {
            Console.WriteLine(message);
        }
        catch (Exception)
        {
        }

        try
        {
            Console.ResetColor();
        }
        catch (Exception)
        {
        }
    }
}