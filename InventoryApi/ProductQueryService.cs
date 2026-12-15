namespace InventoryApi;

public sealed record ProductPage(
    Product[] Items,
    int Page,
    int PageSize,
    int TotalCount);

public sealed class ProductQueryService(IProductRepository repository)
{
    public ProductPage Search(
        string? searchTerm,
        int? stockBelow,
        string sortOrder,
        int page,
        int pageSize,
        bool includeInactive = false)
    {
        IEnumerable<Product> query = repository.GetAll();

        if (!includeInactive)
        {
            query = query.Where(product => product.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string keyword = searchTerm.Trim();
            query = query.Where(product =>
                product.Name.Contains(
                    keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (stockBelow is int limit)
        {
            query = query.Where(product => product.Stock < limit);
        }

        Product[] matches = [.. query];

        IEnumerable<Product> ordered = sortOrder switch
        {
            "price_asc" => matches.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "price_desc" => matches.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            _ => matches.OrderBy(p => p.Id)
        };

        long offset = (page - 1L) * pageSize;

        Product[] items = offset >= matches.Length
            ? []
            : [.. ordered.Skip((int)offset).Take(pageSize)];

        return new ProductPage(items, page, pageSize, matches.Length);
    }
}