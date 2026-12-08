using ShopApp.Core.Constants;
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

        var name = InputReader.ReadText(Texts.EnterProductName);
        var count = InputReader.ReadCount(Texts.EnterCount);
        var price = InputReader.ReadPrice(Texts.EnterPrice);

        categories.PrintList();
        var categoryId = InputReader.ReadId(Texts.EnterProductCategoryId);

        var product = _productService.Create(name, count, price, categoryId);
        string.Format(Messages.ProductCreated, product.Id).PrintSuccess();
    }

    public void Update()
    {
        var id = InputReader.ReadId(Texts.EnterProductId);
        var current = _productService.GetById(id);

        ("Cari məhsul: " + current.ToDisplayString()).PrintInfo();
        Texts.UpdateHint.PrintInfo();

        var name = InputReader.ReadText(Texts.EnterNewProductName);
        var count = InputReader.ReadOptionalCount(Texts.EnterNewCount);
        var price = InputReader.ReadOptionalPrice(Texts.EnterNewPrice);

        _categoryService.GetAll().PrintList();
        var categoryId = InputReader.ReadOptionalId(Texts.EnterNewProductCategoryId);

        if (_productService.Update(id, name, count, price, categoryId))
        {
            Messages.ProductUpdated.PrintSuccess();
            Console.WriteLine(_productService.GetById(id).ToDisplayString());
        }
        else
        {
            Messages.NoChanges.PrintInfo();
        }
    }

    public void Delete()
    {
        var id = InputReader.ReadId(Texts.EnterProductId);
        var product = _productService.GetById(id);

        var confirmed = InputReader.Confirm(string.Format(Messages.DeleteConfirm, product.Name, product.Id));
        if (!confirmed)
        {
            Messages.DeleteCancelled.PrintInfo();
            return;
        }

        _productService.Delete(id);
        Messages.ProductDeleted.PrintSuccess();
    }

    public void GetById()
    {
        var id = InputReader.ReadId(Texts.EnterProductId);
        Console.WriteLine(_productService.GetById(id).ToDisplayString());
    }

    public void Search()
    {
        var text = InputReader.ReadText(Texts.EnterSearchText);
        var products = _productService.SearchByName(text);

        if (products.Count == 0)
        {
            string.Format(Messages.SearchNoResults, text).PrintInfo();
            return;
        }

        products.PrintList();
    }

    public void FilterByCategoryName()
    {
        var name = InputReader.ReadText(Texts.EnterFilterCategoryName);
        var products = _productService.FilterByCategoryName(name);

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