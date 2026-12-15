namespace InventoryApi;

public class Product
{
    public required string Id { get; set; }

    public required string Name { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public bool IsActive { get; set; } = true;

    public string? Description { get; set; }
}