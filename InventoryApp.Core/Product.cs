//描述商品資料

namespace InventoryApp;

public class Product
{
    public required string Id { get; init; }
    public required string Name { get; set; }
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? Description { get; set; }

    // For Deep Copy
    public Product Copy()
    {
        return new Product
        {
            Id = this.Id,
            Name = this.Name,
            Category = this.Category,
            Price = this.Price,
            Stock = this.Stock,
            Description = this.Description
        };
    }
}