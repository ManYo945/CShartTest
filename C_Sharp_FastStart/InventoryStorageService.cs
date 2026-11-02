//協調庫存服務與 Repository
namespace InventoryApp;

public class InventoryStorageService(
    IProductRepository repository)
{
    private readonly IProductRepository _repository = repository;

    public bool Save(
        InventoryService inventory,
        out string message)
    {
        return _repository.TrySave(
            inventory.GetAll(),
            out message
        );
    }

    public bool Load(
        InventoryService inventory,
        out string message)
    {
        if (!_repository.TryLoad(
            out List<Product> products,
            out message))
        {
            return false;
        }

        if (!inventory.ReplaceAll(products))
        {
            message = "載入失敗：商品資料無效或編號重複";
            return false;
        }

        return true;
    }
}