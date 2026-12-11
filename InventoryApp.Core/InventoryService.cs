//維護商品規則、集合、查詢與統計

namespace InventoryApp;

public class InventoryService
{
    private readonly Dictionary<string, Product> _products =
        new(StringComparer.OrdinalIgnoreCase);

    public int Count => _products.Count;

    public bool Add(Product product)
    {
        if (!IsValid(product))
        {
            return false;
        }

        Product normalizedProduct = Normalize(product);

        return _products.TryAdd(
            normalizedProduct.Id,
            normalizedProduct
        );
    }

    private static bool IsValid(Product? product)
    {
        return
            product != null &&
            !string.IsNullOrWhiteSpace(product.Id) &&
            !string.IsNullOrWhiteSpace(product.Name) &&
            product.Price >= 0 &&
            product.Stock >= 0;
    }

    private static Product Normalize(Product product)
    {
        return new Product
        {
            Id = product.Id.Trim(),
            Name = product.Name.Trim(),
            Category = string.IsNullOrWhiteSpace(product.Category)
                ? null
                : product.Category.Trim(),
            Price = product.Price,
            Stock = product.Stock,
            Description =
                string.IsNullOrWhiteSpace(product.Description)
                    ? null
                    : product.Description.Trim()
        };
    }

    public bool TryFind(string id, out Product? product)
    {
        return _products.TryGetValue(id, out product);
    }

    public bool Remove(string id)
    {
        return _products.Remove(id);
    }

    public IReadOnlyCollection<Product> GetAll()
    {
        return _products.Values;
    }

    public List<Product> GetLowStockProducts(int limit)
    {
        return [.. _products.Values
            .Where(product => product.Stock < limit)
            .OrderBy(product => product.Stock)];
    }

    public List<Product> SearchByName(string keyword)
    {
        return [.. _products.Values
            .Where(product => product.Name.Contains(
                keyword,
                StringComparison.OrdinalIgnoreCase
            ))
            .OrderBy(product => product.Name)];
    }

    public int GetTotalStock()
    {
        return _products.Values.Sum(
            product => product.Stock
        );
    }

    public decimal GetTotalValue()
    {
        return _products.Values.Sum(
            product => product.Price * product.Stock
        );
    }

    public decimal GetAveragePrice()
    {
        if (_products.Count == 0)
        {
            return 0;
        }

        return _products.Values.Average(
            product => product.Price
        );
    }

    public bool ReplaceAll(IEnumerable<Product> products)
    {
        Dictionary<string, Product> replacement =
            new(StringComparer.OrdinalIgnoreCase);

        foreach (Product product in products)
        {
            if (!IsValid(product))
            {
                return false;
            }

            Product normalizedProduct = Normalize(product);

            if (!replacement.TryAdd(
                    normalizedProduct.Id,
                    normalizedProduct))
            {
                return false;
            }
        }

        _products.Clear();

        foreach ((string id, Product product) in replacement)
        {
            _products.Add(id, product);
        }

        return true;
    }
}