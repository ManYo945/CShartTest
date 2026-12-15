using System.Collections.Concurrent;
using System.Xml.Linq;

namespace InventoryApi;

public class MemoryProductRepository
    : IProductRepository
{
    private readonly ConcurrentDictionary<
        string,
        Product
    > _products;

    private int _nextProductNumber = 3;

    public MemoryProductRepository()
    {
        _products = new ConcurrentDictionary<
            string,
            Product
        >(
            StringComparer.OrdinalIgnoreCase
        );

        _products.TryAdd(
            "P001",
            new Product
            {
                Id = "P001",
                Name = "螺絲起子",
                Price = 120m,
                Stock = 8,
                Description = "十字螺絲起子"
            }
        );

        _products.TryAdd(
            "P002",
            new Product
            {
                Id = "P002",
                Name = "電鑽",
                Price = 2500m,
                Stock = 3,
                Description = "充電式電鑽"
            }
        );

        _products.TryAdd(
            "P003",
            new Product
            {
                Id = "P003",
                Name = "鍵盤",
                Price = 500m,
                Stock = 6,
                Description = null
            }
        );
    }

    public IReadOnlyCollection<Product> GetAll()
    {
        return [.. _products.Values];
    }

    public Product? Find(string id)
    {
        _products.TryGetValue(
            id,
            out Product? product
        );

        return product;
    }

    public Product Add(
        CreateProductRequest request)
    {
        int number = Interlocked.Increment(
            ref _nextProductNumber
        );

        string id = $"P{number:D3}";

        Product product = new()
        {
            Id = id,
            Name = request.Name!.Trim(),
            Price = request.Price!.Value,
            Stock = request.Stock!.Value,
            Description = NormalizeDescription(
                request.Description
            )
        };

        if (!_products.TryAdd(id, product))
        {
            throw new InvalidOperationException(
                $"無法建立商品 {id}"
            );
        }

        return product;
    }

    public Product? Replace(
        string id,
        ReplaceProductRequest request)
    {
        return Update(id, current => new Product
        {
            Id = current.Id,
            IsActive = current.IsActive,
            Name = request.Name!.Trim(),
            Price = request.Price!.Value,
            Stock = request.Stock!.Value,
            Description = NormalizeDescription(request.Description)
        });
    }

    public Product? UpdateStatus(string id, bool isActive)
    {
        return Update(id, current => new Product
        {
            Id = current.Id,
            IsActive = isActive,
            Name = current.Name,
            Price = current.Price,
            Stock = current.Stock,
            Description = current.Description
        });
    }

    private Product? Update(string id, Func<Product, Product> createReplacement)
    {
        while (true)
        {
            if (!_products.TryGetValue(
                id,
                out Product? existingProduct
            ))
            {
                return null;
            }

            Product replacement = createReplacement(existingProduct);

            bool replaced = _products.TryUpdate(
                id,
                replacement,
                existingProduct
            );

            if (replaced)
            {
                return replacement;
            }

            // 其他 Request 剛好修改了同一筆資料，
            // 重新取得最新版後再嘗試。
        }
    }

    public bool Remove(string id)
    {
        return _products.TryRemove(
            id,
            out Product? _
        );
    }

    private static string? NormalizeDescription(
        string? description)
    {
        return string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }

    public bool ExistsByName(string name)
    {
        return _products.Values.Any(
            product => string.Equals(
                product.Name,
                name.Trim(),
                StringComparison.OrdinalIgnoreCase
            )
        );
    }
}