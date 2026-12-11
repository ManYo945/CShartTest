using InventoryApp;

namespace InventoryApp.Core.Tests;

public class InventoryServiceTests
{
    [Fact]
    public void Add_NewProduct_ReturnsTrueAndIncreasesCount()
    {
        // Arrange：準備測試需要的物件
        InventoryService inventory = new();

        Product product = new()
        {
            Id = "P001",
            Name = "螺絲起子",
            Price = 120m,
            Stock = 8
        };

        // Act：執行要測試的方法
        bool result = inventory.Add(product);

        // Assert：驗證執行結果
        Assert.True(result);
        Assert.Equal(1, inventory.Count);
    }

    [Fact]
    public void Add_DuplicateId_ReturnsFalseAndKeepsOriginalProduct()
    {
        // Arrange
        InventoryService inventory = new();

        Product original = new()
        {
            Id = "P001",
            Name = "螺絲起子",
            Price = 120m,
            Stock = 8
        };

        Product duplicate = new()
        {
            Id = "P001",
            Name = "電鑽",
            Price = 2500m,
            Stock = 3
        };

        inventory.Add(original);

        // Act
        bool result = inventory.Add(duplicate);

        // Assert
        Assert.False(result);
        Assert.Equal(1, inventory.Count);

        bool found = inventory.TryFind(
            "P001",
            out Product? storedProduct
        );

        Assert.True(found);
        Assert.NotNull(storedProduct);
        Assert.Equal(original.Id, storedProduct.Id);
        Assert.Equal(original.Name, storedProduct.Name);
        Assert.Equal(original.Price, storedProduct.Price);
        Assert.Equal(original.Stock, storedProduct.Stock);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(5, 2)]
    [InlineData(6, 3)]
    [InlineData(11, 4)]
    public void GetLowStockProducts_DifferentLimits_ReturnsExpectedCount(
    int limit,
    int expectedCount)
    {
        // Arrange
        InventoryService inventory = CreateInventory();

        // Act
        List<Product> products =
            inventory.GetLowStockProducts(limit);

        // Assert
        Assert.Equal(expectedCount, products.Count);
    }

    [Fact]
    public void GetLowStockProducts_LimitFive_ReturnsProductsBelowFive()
    {
        // Arrange
        InventoryService inventory = CreateInventory();

        // Act
        List<Product> products =
            inventory.GetLowStockProducts(5);

        // Assert
        Assert.Equal(2, products.Count);

        Assert.Contains(
            products,
            product => product.Id == "P001"
        );

        Assert.Contains(
            products,
            product => product.Id == "P002"
        );

        Assert.All(
            products,
            product => Assert.True(product.Stock < 5)
        );
    }

    [Fact]
    public void GetLowStockProducts_ReturnsProductsOrderedByStock()
    {
        // Arrange
        InventoryService inventory = CreateInventory();

        // Act
        List<Product> products =
            inventory.GetLowStockProducts(11);

        // Assert
        int[] actualStocks = [.. products.Select(product => product.Stock)];

        Assert.Equal([0, 4, 5, 10], actualStocks);
    }

    private static InventoryService CreateInventory()
    {
        InventoryService inventory = new();

        inventory.Add(CreateProduct("P001", "零庫存", 0));
        inventory.Add(CreateProduct("P002", "螺絲起子", 4));
        inventory.Add(CreateProduct("P003", "鍵盤", 5));
        inventory.Add(CreateProduct("P004", "電鑽", 10));

        return inventory;
    }

    [Fact]
    public void Remove_ExistingProduct_RemovesProduct()
    {
        // Arrange
        InventoryService inventory = new();
        inventory.Add(CreateProduct("P001", "螺絲起子", 8));

        // Act
        bool result = inventory.Remove("P001");

        // Assert
        Assert.True(result);
        Assert.Equal(0, inventory.Count);

        Assert.False(
            inventory.TryFind("P001", out _)
        );
    }

    [Fact]
    public void Remove_UnknownProduct_ReturnsFalse()
    {
        InventoryService inventory = new();

        bool result = inventory.Remove("UNKNOWN");

        Assert.False(result);
        Assert.Equal(0, inventory.Count);
    }

    [Theory]
    [InlineData("DRILL")]
    [InlineData("drill")]
    [InlineData("DrIlL")]
    public void SearchByName_DifferentLetterCases_FindsProduct(
    string keyword)
    {
        // Arrange
        InventoryService inventory = new();

        inventory.Add(
            CreateProduct("P001", "Electric Drill", 3)
        );

        // Act
        List<Product> results =
            inventory.SearchByName(keyword);

        // Assert
        Product product = Assert.Single(results);
        Assert.Equal("P001", product.Id);
    }

    [Fact]
    public void ReplaceAll_DuplicateIds_ReturnsFalseAndKeepsOriginalData()
    {
        // Arrange
        InventoryService inventory = new();

        Product original =
            CreateProduct("OLD", "原商品", 1);

        inventory.Add(original);

        Product first =
            CreateProduct("P001", "商品一", 5);

        Product duplicate =
            CreateProduct("P001", "重複商品", 10);

        // Act
        bool result =
            inventory.ReplaceAll([first, duplicate]);

        // Assert
        Assert.False(result);
        Assert.Equal(1, inventory.Count);

        Assert.True(
            inventory.TryFind(
                "OLD",
                out Product? storedProduct
            )
        );

        Assert.NotNull(storedProduct);
        Assert.Equal(original.Id, storedProduct.Id);
        Assert.Equal(original.Name, storedProduct.Name);
        Assert.Equal(original.Stock, storedProduct.Stock);
    }

    private static Product CreateProduct(
        string id,
        string name,
        int stock)
    {
        return new Product
        {
            Id = id,
            Name = name,
            Price = 100m,
            Stock = stock
        };
    }
}