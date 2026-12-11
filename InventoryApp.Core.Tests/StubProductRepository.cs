using InventoryApp;

namespace InventoryApp.Core.Tests;

public class StubProductRepository : IProductRepository
{
    public OperationResult SaveResult { get; set; } =
        new(true, "模擬儲存成功");

    public LoadProductsResult LoadResult { get; set; } =
        new(true, [], "模擬載入成功");

    public Task<OperationResult> SaveAsync(
        IEnumerable<Product> products)
    {
        return Task.FromResult(SaveResult);
    }

    public Task<LoadProductsResult> LoadAsync()
    {
        return Task.FromResult(LoadResult);
    }
}