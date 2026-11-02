//在記憶體中模擬商品儲存

namespace InventoryApp;

public class MemoryProductRepository
    : IProductRepository
{
    private List<Product> _savedProducts = [];

    public bool TrySave(
        IEnumerable<Product> products,
        out string message)
    {
        _savedProducts = [.. products.Select(product => product.Copy())];

        message =
            $"已在記憶體儲存 {_savedProducts.Count} 種商品";

        return true;
    }

    public bool TryLoad(
        out List<Product> products,
        out string message)
    {
        products = [.. _savedProducts.Select(product => product.Copy())];

        message =
            $"已從記憶體載入 {products.Count} 種商品";

        return true;
    }
}