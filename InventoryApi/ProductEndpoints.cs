namespace InventoryApi;

public static class ProductEndpoints
{
    public static void Map(
        WebApplication app,
        int defaultPageSize,
        int maxPageSize)
    {
        RouteGroupBuilder products = app.MapGroup("/api/products");

        products.MapGet(
            "",
            (
                string? q,
                int? stockBelow,
                string? sort,
                int? page,
                int? pageSize,
                bool? includeInactive,
                ProductQueryService productQuery
            ) =>
            {
                int currentPage = page ?? 1;
                int size = pageSize ?? defaultPageSize;
                string sortOrder = sort ?? "id";

                var errors = new Dictionary<string, string[]>();

                if (currentPage < 1)
                    errors["page"] = ["頁碼必須從 1 開始"];

                if (size < 1 || size > maxPageSize)
                    errors["pageSize"] = ["每頁筆數必須介於 1 到 100"];

                if (stockBelow < 0)
                    errors["stockBelow"] = ["庫存門檻不可小於 0"];

                if (sortOrder is not ("id" or "price_asc" or "price_desc"))
                    errors["sort"] = ["排序只接受 id、price_asc 或 price_desc"];

                if (errors.Count > 0)
                    return Results.ValidationProblem(errors);

                ProductPage result = productQuery.Search(
                    q, stockBelow, sortOrder, currentPage, size, includeInactive ?? false);

                return Results.Ok(result);
            }
        );

        products.MapGet(
            "/{id}",
            (
                string id,
                IProductRepository repository,
                HttpContext context
            ) =>
            {
                Product? product = repository.Find(id);

                if (product is null)
                {
                    return ApiProblems.ProductNotFound(
                        context,
                        id
                    );
                }

                return Results.Ok(product);
            }
        );

        products.MapPost(
            "",
            (
                CreateProductRequest request,
                ProductCreationService service,
                HttpContext context
            ) =>
            {
                Product? product = service.Create(request);

                if (product is null)
                {
                    return ApiProblems.DuplicateProductName(
                        context,
                        request.Name!.Trim()
                    );
                }

                return Results.Created(
                    $"/api/products/{product.Id}",
                    product
                );
            }
        )
        .AddEndpointFilter<
            ValidationFilter<CreateProductRequest>
        >().RequireAuthorization("ManageProducts");

        products.MapPut(
            "/{id}",
            (
                string id,
                ReplaceProductRequest request,
                IProductRepository repository,
                HttpContext context
            ) =>
            {
                Product? product = repository.Replace(
                    id,
                    request
                );

                if (product is null)
                {
                    return ApiProblems.ProductNotFound(
                        context,
                        id
                    );
                }

                return Results.Ok(product);
            }
        )
        .AddEndpointFilter<
            ValidationFilter<ReplaceProductRequest>
        >().RequireAuthorization("ManageProducts");

        products.MapPatch(
            "/{id}/status",
            (
                string id,
                UpdateProductStatusRequest request,
                IProductRepository repository,
                HttpContext context
            ) =>
            {
                Product? product = repository.UpdateStatus(id, request.IsActive!.Value);

                return product is null
                    ? ApiProblems.ProductNotFound(context, id)
                    : Results.Ok(product);
            }
        )
        .AddEndpointFilter<ValidationFilter<UpdateProductStatusRequest>>()
        .RequireAuthorization("ManageProducts");

        products.MapDelete(
            "/{id}",
            (
                string id,
                IProductRepository repository,
                HttpContext context
            ) =>
            {
                bool removed = repository.Remove(id);

                if (!removed)
                {
                    return ApiProblems.ProductNotFound(
                        context,
                        id
                    );
                }

                return Results.NoContent();
            }
        ).RequireAuthorization("DeleteProducts");
    }
}