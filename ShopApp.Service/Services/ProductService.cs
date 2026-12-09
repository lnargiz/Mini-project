using ShopApp.Core.Constants;
using ShopApp.Core.Exceptions;
using ShopApp.Core.Extensions;
using ShopApp.Core.Models;
using ShopApp.Data;
using ShopApp.Service.Interfaces;

namespace ShopApp.Service.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public Product Create(string? name, int count, decimal price, int categoryId)
    {
        var cleanName = ValidateName(name);
        ValidateCount(count);
        ValidatePrice(price);

        var category = _db.Categories.FirstOrDefault(c => c.Id == categoryId)
            ?? throw new NotFoundException(string.Format(Messages.CategoryNotFound, categoryId));

        var product = new Product(_db.NextProductId(), cleanName, count, price, category);
        _db.AddProduct(product);
        return product;
    }

    // Əvvəl hamısı yoxlanır, sonra tətbiq olunur: xəta olarsa heç nə dəyişmir
    public bool Update(int id, string? name, int? count, decimal? price, int? categoryId)
    {
        var product = FindOrThrow(id);

        string? newName = null;
        if (name.NormalizeName().Length > 0)
        {
            newName = ValidateName(name, product.Id);
        }

        if (count.HasValue)
        {
            ValidateCount(count.Value);
        }

        if (price.HasValue)
        {
            ValidatePrice(price.Value);
        }

        Category? newCategory = null;
        if (categoryId.HasValue)
        {
            newCategory = _db.Categories.FirstOrDefault(c => c.Id == categoryId.Value)
                ?? throw new NotFoundException(Messages.UpdateCategoryMissing);
        }

        var changed = false;

        if (newName != null && newName != product.Name)
        {
            product.Name = newName;
            changed = true;
        }

        if (count.HasValue && count.Value != product.Count)
        {
            product.Count = count.Value;
            changed = true;
        }

        if (price.HasValue && price.Value != product.Price)
        {
            product.Price = price.Value;
            changed = true;
        }

        if (newCategory != null && newCategory.Id != product.Category.Id)
        {
            product.Category = newCategory;
            changed = true;
        }

        return changed;
    }

    public void Delete(int id)
    {
        var product = FindOrThrow(id);
        _db.RemoveProduct(product);
    }

    public Product GetById(int id)
    {
        return FindOrThrow(id);
    }

    public List<Product> SearchByName(string? searchText)
    {
        var text = InputValidator.ValidateSearchText(
            searchText, Limits.ProductNameMaxLength, Messages.SearchTooLong, Messages.EmptySearch);

        return _db.Products.Where(p => p.Name.ContainsIgnoreCase(text)).ToList();
    }

    public List<Product> FilterByCategoryName(string? categoryName)
    {
        var name = InputValidator.ValidateSearchText(
            categoryName, Limits.CategoryNameMaxLength, Messages.CategoryNameTooLong, Messages.EmptyFilter);

        var matchingIds = _db.Categories
            .Where(c => c.Name.EqualsIgnoreCase(name))
            .Select(c => c.Id)
            .ToList();

        if (matchingIds.Count == 0)
        {
            throw new NotFoundException(string.Format(Messages.FilterCategoryNotFound, name));
        }

        return _db.Products.Where(p => matchingIds.Contains(p.Category.Id)).ToList();
    }

    // Orijinal siyahı dəyişmir; eyni qiymətlilər Id sırası ilə gəlir
    public List<Product> SortByPrice()
    {
        return _db.Products.OrderBy(p => p.Price).ThenBy(p => p.Id).ToList();
    }

    public List<Product> GetAll()
    {
        return _db.Products.ToList();
    }

    // Adı təmizləyir, qaydaları yoxlayır və unikallığa baxır (ignoreProductId: yenilənən məhsulun özü)
    public string ValidateName(string? name, int? ignoreProductId = null)
    {
        var cleanName = InputValidator.ValidateName(name, Limits.ProductNameMaxLength, Messages.ProductNameTooLong);
        EnsureNameIsUnique(cleanName, ignoreProductId);
        return cleanName;
    }

    public void ValidateCount(int count)
    {
        InputValidator.ValidateCount(count);
    }

    public void ValidatePrice(decimal price)
    {
        InputValidator.ValidatePrice(price);
    }

    private Product FindOrThrow(int id)
    {
        return _db.Products.FirstOrDefault(p => p.Id == id)
            ?? throw new NotFoundException(string.Format(Messages.ProductNotFound, id));
    }

    private void EnsureNameIsUnique(string name, int? ignoreId)
    {
        var existing = _db.Products.FirstOrDefault(p => p.Id != ignoreId && p.Name.EqualsIgnoreCase(name));

        if (existing != null)
        {
            throw new BusinessRuleException(string.Format(Messages.ProductNameExists, existing.Name, existing.Id));
        }
    }
}