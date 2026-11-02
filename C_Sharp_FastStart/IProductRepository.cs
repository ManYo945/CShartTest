//定義商品儲存與載入契約
namespace InventoryApp;

public interface IProductRepository
{
    bool TrySave(
        IEnumerable<Product> products,
        out string message
    );

    bool TryLoad(
        out List<Product> products,
        out string message
    );
}