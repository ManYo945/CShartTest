using InventoryApp;

namespace InventoryApp.Core.Tests;

public class SpyProductRepository : IProductRepository
{
    public int SaveCallCount { get; private set; }

    public int LoadCallCount { get; private set; }

    public List<Product> SavedProducts { get; private set; } = [];

    public OperationResult SaveResult { get; set; } =
        new(true, "模擬儲存成功");

    public LoadProductsResult LoadResult { get; set; } =
        new(true, [], "模擬載入成功");

    public Task<OperationResult> SaveAsync(
        IEnumerable<Product> products)
    {
        SaveCallCount++;

        SavedProducts = [.. products];

        return Task.FromResult(SaveResult);
    }

    public Task<LoadProductsResult> LoadAsync()
    {
        LoadCallCount++;

        return Task.FromResult(LoadResult);
    }
}