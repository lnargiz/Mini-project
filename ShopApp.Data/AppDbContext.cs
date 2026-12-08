using ShopApp.Core.Constants;
using ShopApp.Core.Exceptions;
using ShopApp.Core.Models;

namespace ShopApp.Data;

public class AppDbContext
{
    private int _lastCategoryId;
    private int _lastProductId;

    public List<Category> Categories { get; } = new();
    public List<Product> Products { get; } = new();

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
