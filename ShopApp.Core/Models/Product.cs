namespace ShopApp.Core.Models;

public class Product
{
    public Product(int id, string name, int count, decimal price, Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        Id = id;
        Name = name;
        Count = count;
        Price = price;
        Category = category;
        CreatedDate = DateTime.Now;
    }

    // Id və CreatedDate yalnız yaradılanda təyin olunur, sonra dəyişmir
    public int Id { get; }
    public string Name { get; set; }
    public int Count { get; set; }
    public decimal Price { get; set; }
    public Category Category { get; set; }
    public DateTime CreatedDate { get; }
}