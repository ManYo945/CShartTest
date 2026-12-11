//在記憶體中模擬商品儲存

namespace InventoryApp;

public class MemoryProductRepository
    : IProductRepository
{
    private List<Product> _savedProducts = [];

    public Task<OperationResult> SaveAsync(
        IEnumerable<Product> products)
    {
        _savedProducts = [.. products.Select(product => product.Copy())];

        OperationResult result = new(
            true,
            $"已在記憶體儲存 {_savedProducts.Count} 種商品"
        );

        return Task.FromResult(result);
    }

    public Task<LoadProductsResult> LoadAsync()
    {
        List<Product> products =
            [.. _savedProducts.Select(
                product => product.Copy()
            )];

        LoadProductsResult result = new(
            true,
            products,
            $"已從記憶體載入 {products.Count} 種商品"
        );

        return Task.FromResult(result);
    }
}