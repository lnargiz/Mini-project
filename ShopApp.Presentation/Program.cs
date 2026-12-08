using System.Text;
using ShopApp.Core.Constants;
using ShopApp.Core.Exceptions;
using ShopApp.Data;
using ShopApp.Presentation;
using ShopApp.Presentation.Extensions;
using ShopApp.Presentation.Menus;
using ShopApp.Service.Services;

try
{
    Console.OutputEncoding = Encoding.UTF8;
    Console.InputEncoding = Encoding.UTF8;
}
catch (Exception)
{
    // Kodlaşdırmanı dəyişmək mümkün deyilsə, standart ilə davam edirik
}

var db = new AppDbContext();
var categoryService = new CategoryService(db);
var productService = new ProductService(db);

var categoryMenu = new CategoryMenu(categoryService);
var productMenu = new ProductMenu(productService, categoryService);

while (true)
{
    var exit = false;
    var skipPause = false;

    try
    {
        Texts.PrintMenu();
        var choice = InputReader.ReadMenuChoice();

        // Giriş tələb edən əməliyyatlarda exit göstərişi çıxır
        if (choice is 1 or 2 or 3 or 4 or 6 or 8 or 9 or 10 or 11 or 12 or 13)
        {
            Texts.ExitHint.PrintInfo();
        }

        switch (choice)
        {
            case 0: exit = true; break;
            case 1: categoryMenu.Create(); break;
            case 2: categoryMenu.Update(); break;
            case 3: categoryMenu.Delete(); break;
            case 4: categoryMenu.GetById(); break;
            case 5: categoryMenu.SortByName(); break;
            case 6: categoryMenu.Search(); break;
            case 7: categoryMenu.GetAll(); break;
            case 8: productMenu.Create(); break;
            case 9: productMenu.Update(); break;
            case 10: productMenu.Delete(); break;
            case 11: productMenu.GetById(); break;
            case 12: productMenu.Search(); break;
            case 13: productMenu.FilterByCategoryName(); break;
            case 14: productMenu.SortByPrice(); break;
            case 15: productMenu.GetAll(); break;
        }
    }
    catch (ExitRequestedException)
    {
        // İstifadəçi exit yazdı: Enter gözləmədən menyuya qayıdırıq
        skipPause = true;
    }
    catch (AppException ex)
    {
        ex.Message.PrintError();
    }
    catch (Exception)
    {
        Messages.UnexpectedError.PrintError();
    }

    if (exit)
    {
        break;
    }

    if (InputReader.IsClosed)
    {
        Messages.InputClosed.PrintInfo();
        break;
    }

    if (!skipPause)
    {
        InputReader.WaitForEnter();

        if (InputReader.IsClosed)
        {
            break;
        }
    }

    PrintExtensions.ClearScreen();
}

Texts.Goodbye.PrintInfo();