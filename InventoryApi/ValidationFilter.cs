namespace InventoryApi;

public class ValidationFilter<TRequest>
    : IEndpointFilter
    where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        TRequest? request = context.Arguments
            .OfType<TRequest>()
            .FirstOrDefault();

        if (request is null)
        {
            return Results.BadRequest(new
            {
                Message =
                    $"Request Body 缺少 " +
                    $"{typeof(TRequest).Name}"
            });
        }

        Dictionary<string, string[]> errors =
            RequestValidator.Validate(request);

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(
                errors,
                type:
                    "urn:inventory-api:problem:" +
                    "validation-failed",
                title: "Request 驗證失敗",
                statusCode:
                    StatusCodes.Status400BadRequest,
                detail: "一個或多個欄位不符合規則",
                instance:
                    context.HttpContext.Request.Path,
                extensions:
                    new Dictionary<string, object?>
                    {
                        ["code"] = "validation_failed"
                    }
            );
        }

        return await next(context);
    }
}