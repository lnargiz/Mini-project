using System.Globalization;
using ShopApp.Core.Constants;
using ShopApp.Core.Exceptions;
using ShopApp.Core.Extensions;
using ShopApp.Core.Models;
using ShopApp.Data;
using ShopApp.Service.Interfaces;

namespace ShopApp.Service.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public Category Create(string name)
    {
        var cleanName = InputValidator.ValidateName(name, Limits.CategoryNameMaxLength, Messages.CategoryNameTooLong);
        EnsureNameIsUnique(cleanName, null);

        var category = new Category
        {
            Id = _db.NextCategoryId(),
            Name = cleanName,
            CreatedDate = DateTime.Now
        };

        _db.Categories.Add(category);
        return category;
    }

    // true: dəyişiklik oldu, false: dəyişiklik olmadı
    public bool Update(int id, string? newName)
    {
        var category = FindOrThrow(id);

        if (string.IsNullOrWhiteSpace(newName))
        {
            return false;
        }

        var cleanName = InputValidator.ValidateName(newName, Limits.CategoryNameMaxLength, Messages.CategoryNameTooLong);

        if (cleanName == category.Name)
        {
            return false;
        }

        EnsureNameIsUnique(cleanName, category.Id);
        category.Name = cleanName;
        return true;
    }

    public Category GetDeletable(int id)
    {
        var category = FindOrThrow(id);

        if (_db.Products.Any(p => p.Category.Id == id))
        {
            throw new BusinessRuleException(Messages.CategoryHasProducts);
        }

        return category;
    }

    public void Delete(int id)
    {
        var category = GetDeletable(id);
        _db.Categories.Remove(category);
    }

    public Category GetById(int id)
    {
        return FindOrThrow(id);
    }

    public List<Category> SortByName()
    {
        return _db.Categories.OrderBy(c => c.Name, GetNameComparer()).ToList();
    }

    public List<Category> SearchByName(string searchText)
    {
        var text = InputValidator.ValidateSearchText(searchText);
        return _db.Categories.Where(c => c.Name.ContainsIgnoreCase(text)).ToList();
    }

    public List<Category> GetAll()
    {
        return new List<Category>(_db.Categories);
    }

    private Category FindOrThrow(int id)
    {
        return _db.Categories.FirstOrDefault(c => c.Id == id)
            ?? throw new NotFoundException(string.Format(Messages.CategoryNotFound, id));
    }

    private void EnsureNameIsUnique(string name, int? ignoreId)
    {
        var existing = _db.Categories.FirstOrDefault(c => c.Id != ignoreId && c.Name.EqualsIgnoreCase(name));

        if (existing != null)
        {
            throw new BusinessRuleException(string.Format(Messages.CategoryNameExists, existing.Name, existing.Id));
        }
    }

    // Azərbaycan əlifbası ilə sıralama; mühitdə yoxdursa cari mədəniyyətə keçir
    private static StringComparer GetNameComparer()
    {
        try
        {
            return StringComparer.Create(new CultureInfo("az-Latn-AZ"), true);
        }
        catch (CultureNotFoundException)
        {
            return StringComparer.CurrentCultureIgnoreCase;
        }
    }
}