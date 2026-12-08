namespace ShopApp.Core.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal Price { get; set; }
    public Category Category { get; set; } = null!;
    public DateTime CreatedDate { get; set; }
}