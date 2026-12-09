using ShopApp.Core.Constants;
using ShopApp.Core.Exceptions;
using ShopApp.Core.Models;

namespace ShopApp.Data;

public class AppDbContext
{
    private readonly List<Category> _categories = new();
    private readonly List<Product> _products = new();

    private int _lastCategoryId;
    private int _lastProductId;

    // Xaricə yalnız oxumaq üçün açılır; əlavə və silmə aşağıdakı metodlarla edilir
    public IReadOnlyList<Category> Categories => _categories.AsReadOnly();
    public IReadOnlyList<Product> Products => _products.AsReadOnly();

    public void AddCategory(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);
        _categories.Add(category);
    }

    public void RemoveCategory(Category category)
    {
        _categories.Remove(category);
    }

    public void AddProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        _products.Add(product);
    }

    public void RemoveProduct(Product product)
    {
        _products.Remove(product);
    }

    // Sayğac yalnız artır, silinən Id təkrar verilmir
    public int NextCategoryId()
    {
        if (_lastCategoryId == int.MaxValue)
        {
            throw new BusinessRuleException(Messages.IdLimitReached);
        }

        return ++_lastCategoryId;
    }

    public int NextProductId()
    {
        if (_lastProductId == int.MaxValue)
        {
            throw new BusinessRuleException(Messages.IdLimitReached);
        }

        return ++_lastProductId;
    }
}