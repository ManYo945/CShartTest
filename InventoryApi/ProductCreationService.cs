namespace InventoryApi;

public sealed class ProductCreationService(IProductRepository repository)
{
    // 回傳 null 表示商品名稱已存在。
    public Product? Create(CreateProductRequest request)
    {
        string name = request.Name!.Trim();

        if (repository.ExistsByName(name))
        {
            return null;
        }

        return repository.Add(request);
    }
}