namespace InventoryApi;

public interface IProductRepository
{
    IReadOnlyCollection<Product> GetAll();

    Product? Find(string id);

    Product Add(CreateProductRequest request);

    Product? Replace(
        string id,
        ReplaceProductRequest request
    );

    Product? UpdateStatus(string id, bool isActive);

    bool Remove(string id);

    bool ExistsByName(string name);
}