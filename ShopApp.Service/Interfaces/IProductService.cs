using ShopApp.Core.Models;

namespace ShopApp.Service.Interfaces;

public interface IProductService
{
    Product Create(string? name, int count, decimal price, int categoryId);
    bool Update(int id, string? name, int? count, decimal? price, int? categoryId);
    void Delete(int id);
    Product GetById(int id);
    List<Product> SearchByName(string? searchText);
    List<Product> FilterByCategoryName(string? categoryName);
    List<Product> SortByPrice();
    List<Product> GetAll();

    // Menyu sahələri bir-bir yoxlaya bilsin deyə
    string ValidateName(string? name, int? ignoreProductId = null);
    void ValidateCount(int count);
    void ValidatePrice(decimal price);
}