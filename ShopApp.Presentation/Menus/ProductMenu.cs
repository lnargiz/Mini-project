using ShopApp.Core.Constants;
using ShopApp.Core.Extensions;
using ShopApp.Presentation.Extensions;
using ShopApp.Service.Interfaces;

namespace ShopApp.Presentation.Menus;

public class ProductMenu
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductMenu(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public void Create()
    {
        var categories = _categoryService.GetAll();

        if (categories.Count == 0)
        {
            Messages.NoCategoryForProduct.PrintInfo();
            return;
        }

        var name = InputReader.Ask(Texts.EnterProductName,
            text => _productService.ValidateName(text));

        // Say 0 ola bildiyi üçün burada çıxış "exit" ilədir
        var count = InputReader.Ask(Texts.EnterCount, text =>
        {
            var value = InputReader.ParseCount(text);
            _productService.ValidateCount(value);
            return value;
        }, InputReader.WordExit);

        var price = InputReader.Ask(Texts.EnterPrice, text =>
        {
            var value = InputReader.ParsePrice(text);
            _productService.ValidatePrice(value);
            return value;
        });

        categories.PrintList();
        var category = InputReader.Ask(Texts.EnterProductCategoryId,
            text => _categoryService.GetById(InputReader.ParseId(text)));

        var product = _productService.Create(name, count, price, category.Id);
        string.Format(Messages.ProductCreated, product.Id).PrintSuccess();
    }

    // Bütün sahələr toplanır, dəyişiklik yalnız sonda tətbiq olunur.
    // Hər hansı sualda cəhdlər bitərsə və ya çıxış yazılarsa, məhsul dəyişmir.
    public void Update()
    {
        var current = InputReader.Ask(Texts.EnterProductId,
            text => _productService.GetById(InputReader.ParseId(text)));

        ("Cari məhsul: " + current.ToDisplayString()).PrintInfo();
        Texts.UpdateHint.PrintInfo();

        var name = InputReader.Ask<string?>(Texts.EnterNewProductName,
            text => text.Length == 0 ? null : _productService.ValidateName(text, current.Id));

        var count = InputReader.Ask(Texts.EnterNewCount, text =>
        {
            if (text.Length == 0)
            {
                return (int?)null;
            }

            var value = InputReader.ParseCount(text);
            _productService.ValidateCount(value);
            return (int?)value;
        }, InputReader.WordExit);

        var price = InputReader.Ask(Texts.EnterNewPrice, text =>
        {
            if (text.Length == 0)
            {
                return (decimal?)null;
            }

            var value = InputReader.ParsePrice(text);
            _productService.ValidatePrice(value);
            return (decimal?)value;
        });

        _categoryService.GetAll().PrintList();
        var categoryId = InputReader.Ask(Texts.EnterNewProductCategoryId, text =>
        {
            if (text.Length == 0)
            {
                return (int?)null;
            }

            return (int?)_categoryService.GetById(InputReader.ParseId(text)).Id;
        });

        if (_productService.Update(current.Id, name, count, price, categoryId))
        {
            Messages.ProductUpdated.PrintSuccess();
            Console.WriteLine(_productService.GetById(current.Id).ToDisplayString());
        }
        else
        {
            Messages.NoChanges.PrintInfo();
        }
    }

    public void Delete()
    {
        var product = InputReader.Ask(Texts.EnterProductId,
            text => _productService.GetById(InputReader.ParseId(text)));

        var confirmed = InputReader.Confirm(string.Format(Messages.DeleteConfirm, product.Name, product.Id));
        if (!confirmed)
        {
            Messages.DeleteCancelled.PrintInfo();
            return;
        }

        _productService.Delete(product.Id);
        Messages.ProductDeleted.PrintSuccess();
    }

    public void GetById()
    {
        var product = InputReader.Ask(Texts.EnterProductId,
            text => _productService.GetById(InputReader.ParseId(text)));

        Console.WriteLine(product.ToDisplayString());
    }

    public void Search()
    {
        var searchText = string.Empty;

        var products = InputReader.Ask(Texts.EnterSearchText, text =>
        {
            searchText = text.NormalizeName();
            return _productService.SearchByName(text);
        }, InputReader.WordExit);

        if (products.Count == 0)
        {
            string.Format(Messages.SearchNoResults, searchText).PrintInfo();
            return;
        }

        products.PrintList();
    }

    public void FilterByCategoryName()
    {
        var products = InputReader.Ask(Texts.EnterFilterCategoryName,
            text => _productService.FilterByCategoryName(text), InputReader.WordExit);

        if (products.Count == 0)
        {
            Messages.FilterNoProducts.PrintInfo();
            return;
        }

        products.PrintList();
    }

    public void SortByPrice()
    {
        var products = _productService.SortByPrice();

        if (products.Count == 0)
        {
            Messages.NoProducts.PrintInfo();
            return;
        }

        products.PrintList();
    }

    public void GetAll()
    {
        var products = _productService.GetAll();

        if (products.Count == 0)
        {
            Messages.NoProducts.PrintInfo();
            return;
        }

        products.PrintList();
    }
}