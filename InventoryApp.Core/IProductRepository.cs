namespace InventoryApp;

public interface IProductRepository
{
    Task<OperationResult> SaveAsync(
        IEnumerable<Product> products
    );

    Task<LoadProductsResult> LoadAsync();
}