//協調庫存服務與 Repository
namespace InventoryApp;

public class InventoryStorageService(
    IProductRepository repository)
{
    private readonly IProductRepository _repository = repository;

    public Task<OperationResult> SaveAsync(
        InventoryService inventory)
    {
        return _repository.SaveAsync(
            inventory.GetAll()
        );
    }

    public async Task<OperationResult> LoadAsync(
        InventoryService inventory)
    {
        LoadProductsResult loadResult =
            await _repository.LoadAsync();

        if (!loadResult.Success)
        {
            return new OperationResult(
                false,
                loadResult.Message
            );
        }

        if (!inventory.ReplaceAll(
            loadResult.Products))
        {
            return new OperationResult(
                false,
                "載入失敗：商品資料無效或編號重複"
            );
        }

        return new OperationResult(
            true,
            loadResult.Message
        );
    }
}