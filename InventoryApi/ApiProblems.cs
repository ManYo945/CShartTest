namespace InventoryApi;

public static class ApiProblems
{
    public static IResult ProductNotFound(
        HttpContext context,
        string id)
    {
        return Results.Problem(
            type:
                "urn:inventory-api:problem:" +
                "product-not-found",
            title: "找不到商品",
            statusCode:
                StatusCodes.Status404NotFound,
            detail: $"商品 {id} 不存在",
            instance: context.Request.Path,
            extensions:
                new Dictionary<string, object?>
                {
                    ["code"] = "product_not_found",
                    ["productId"] = id
                }
        );
    }

    public static IResult DuplicateProductName(
        HttpContext context,
        string name)
    {
        return Results.Problem(
            type:
                "urn:inventory-api:problem:" +
                "duplicate-product-name",
            title: "商品名稱重複",
            statusCode:
                StatusCodes.Status409Conflict,
            detail: $"商品名稱「{name}」已經存在",
            instance: context.Request.Path,
            extensions:
                new Dictionary<string, object?>
                {
                    ["code"] =
                        "duplicate_product_name",
                    ["productName"] = name
                }
        );
    }
}