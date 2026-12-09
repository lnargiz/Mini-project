namespace ShopApp.Core.Models;

public class Category
{
    public Category(int id, string name)
    {
        Id = id;
        Name = name;
        CreatedDate = DateTime.Now;
    }

    // Id və CreatedDate yalnız yaradılanda təyin olunur, sonra dəyişmir
    public int Id { get; }
    public string Name { get; set; }
    public DateTime CreatedDate { get; }
}