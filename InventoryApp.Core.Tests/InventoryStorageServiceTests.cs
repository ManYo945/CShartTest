using InventoryApp;
using Moq;

namespace InventoryApp.Core.Tests;

public class InventoryStorageServiceTests
{
    [Fact]
    public async Task SaveAsync_WithProduct_SavesProductSuccessfully()
    {
        // Arrange
        MemoryProductRepository repository = new();
        InventoryStorageService storage = new(repository);

        InventoryService inventory = new(); 

        inventory.Add(new Product
        {
            Id = "P001",
            Name = "螺絲起子",
            Price = 120m,
            Stock = 8
        });

        // Act
        OperationResult result =
            await storage.SaveAsync(inventory);

        LoadProductsResult loadResult =
            await repository.LoadAsync();

        // Assert
        Assert.True(result.Success);

        Product savedProduct =
            Assert.Single(loadResult.Products);

        Assert.Equal("P001", savedProduct.Id);
        Assert.Equal("螺絲起子", savedProduct.Name);
    }

    [Fact]
    public async Task LoadAsync_WithSavedProduct_ReplacesInventory()
    {
        // Arrange
        MemoryProductRepository repository = new();

        Product savedProduct = new()
        {
            Id = "P002",
            Name = "電鑽",
            Price = 2500m,
            Stock = 3
        };

        await repository.SaveAsync([savedProduct]);

        InventoryService inventory = new();

        inventory.Add(new Product
        {
            Id = "OLD",
            Name = "舊商品",
            Price = 1m,
            Stock = 1
        });

        InventoryStorageService storage = new(repository);

        // Act
        OperationResult result =
            await storage.LoadAsync(inventory);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(1, inventory.Count);

        Assert.False(
            inventory.TryFind("OLD", out _)
        );

        Assert.True(
            inventory.TryFind(
                "P002",
                out Product? loadedProduct
            )
        );

        Assert.NotNull(loadedProduct);
        Assert.Equal("電鑽", loadedProduct.Name);
    }

    [Fact]
    public async Task LoadAsync_RepositoryFails_ReturnsFailureAndKeepsInventory()
    {
        // Arrange
        Mock<IProductRepository> repositoryMock = new();

        repositoryMock
            .Setup(repository => repository.LoadAsync())
            .ReturnsAsync(new LoadProductsResult(
                false,
                [],
                "模擬載入失敗"
            ));

        Product original = new()
        {
            Id = "OLD",
            Name = "原商品",
            Price = 100m,
            Stock = 5
        };

        InventoryService inventory = new();
        inventory.Add(original);

        InventoryStorageService storage =
            new(repositoryMock.Object);

        // Act
        OperationResult result =
            await storage.LoadAsync(inventory);

        // Assert：結果
        Assert.False(result.Success);
        Assert.Equal("模擬載入失敗", result.Message);

        // Assert：原資料未變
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
        Assert.Equal(original.Price, storedProduct.Price);
        Assert.Equal(original.Stock, storedProduct.Stock);

        // Assert：互動
        repositoryMock.Verify(
            repository => repository.LoadAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task LoadAsync_DuplicateIds_ReturnsFailureAndKeepsInventory()
    {
        // Arrange
        Product first = new()
        {
            Id = "P001",
            Name = "商品一",
            Price = 100m,
            Stock = 1
        };

        Product duplicate = new()
        {
            Id = "P001",
            Name = "重複商品",
            Price = 200m,
            Stock = 2
        };

        StubProductRepository repository = new()
        {
            LoadResult = new LoadProductsResult(
                true,
                [first, duplicate],
                "載入完成"
            )
        };

        InventoryService inventory = new();

        inventory.Add(new Product
        {
            Id = "OLD",
            Name = "原商品",
            Price = 50m,
            Stock = 3
        });

        InventoryStorageService storage = new(repository);

        // Act
        OperationResult result =
            await storage.LoadAsync(inventory);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("編號重複", result.Message);

        Assert.Equal(1, inventory.Count);
        Assert.True(inventory.TryFind("OLD", out _));
    }

    [Fact]
    public async Task SaveAsync_CallsRepositoryOnce()
    {
        // Arrange
        SpyProductRepository repository = new();
        InventoryStorageService storage = new(repository);

        InventoryService inventory = new();

        inventory.Add(new Product
        {
            Id = "P001",
            Name = "螺絲起子",
            Price = 120m,
            Stock = 8
        });

        // Act
        OperationResult result =
            await storage.SaveAsync(inventory);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(1, repository.SaveCallCount);
    }

    [Fact]
    public async Task SaveAsync_PassesAllProductsToRepository()
    {
        // Arrange
        Mock<IProductRepository> repositoryMock = new();

        repositoryMock
            .Setup(repository => repository.SaveAsync(
                It.IsAny<IEnumerable<Product>>()
            ))
            .ReturnsAsync(new OperationResult(
                true,
                "模擬儲存成功"
            ));

        InventoryService inventory = new();

        inventory.Add(CreateProduct("P001"));
        inventory.Add(CreateProduct("P002"));

        InventoryStorageService storage =
            new(repositoryMock.Object);

        // Act
        OperationResult result =
            await storage.SaveAsync(inventory);

        // Assert
        Assert.True(result.Success);

        repositoryMock.Verify(
            repository => repository.LoadAsync(),
            Times.Never
        );
        repositoryMock.Verify(
            repository => repository.SaveAsync(
                It.Is<IEnumerable<Product>>(
                    products =>
                        products.Count() == 2 &&
                        products.Any(p => p.Id == "P001") &&
                        products.Any(p => p.Id == "P002")
                )
            ),
            Times.Once
        );
    }

    [Fact]
    public async Task SaveAsync_RepositoryReturnsFailure_ReturnsFailure()
    {
        // Arrange
        Mock<IProductRepository> repositoryMock = new();

        repositoryMock
            .Setup(repository => repository.SaveAsync(
                It.IsAny<IEnumerable<Product>>()
            ))
            .ReturnsAsync(new OperationResult(
                false,
                "模擬儲存失敗"
            ));

        InventoryService inventory = new();

        InventoryStorageService storage =
            new(repositoryMock.Object);

        // Act
        OperationResult result =
            await storage.SaveAsync(inventory);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("模擬儲存失敗", result.Message);

        repositoryMock.Verify(
            repository => repository.SaveAsync(
                It.IsAny<IEnumerable<Product>>()
            ),
            Times.Once
        );
    }

    [Fact]
    public async Task SaveAsync_RepositoryThrows_PropagatesException()
    {
        // Arrange
        Mock<IProductRepository> repositoryMock = new(MockBehavior.Strict);

        repositoryMock
            .Setup(repository => repository.SaveAsync(
                It.IsAny<IEnumerable<Product>>()
            ))
            .ThrowsAsync(new InvalidOperationException(
                "Repository 發生非預期錯誤"
            ));

        InventoryService inventory = new();

        InventoryStorageService storage =
            new(repositoryMock.Object);

        // Act
        InvalidOperationException exception =
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => storage.SaveAsync(inventory)
            );

        // Assert
        Assert.Equal(
            "Repository 發生非預期錯誤",
            exception.Message
        );
    }

    private static Product CreateProduct(
        string id,
        string name = "測試商品",
        int stock = 1)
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