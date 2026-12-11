namespace InventoryApp;

public sealed record OperationResult(
    bool Success,
    string Message
);

public sealed record LoadProductsResult(
    bool Success,
    List<Product> Products,
    string Message
);