using ShopApp.Core.Models;

namespace ShopApp.Service.Interfaces;

public interface ICategoryService
{
    Category Create(string? name);
    bool Update(int id, string? newName);
    Category GetDeletable(int id);
    void Delete(int id);
    Category GetById(int id);
    List<Category> SortByName();
    List<Category> SearchByName(string? searchText);
    List<Category> GetAll();
}