using InventoryApi;
using Microsoft.AspNetCore.Diagnostics;
using System.Diagnostics;
using System.Text;
using System.Timers;

Console.OutputEncoding = Encoding.UTF8;

WebApplicationBuilder builder =
    WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<
    IProductRepository,
    MemoryProductRepository
>();
builder.Services.AddScoped<ProductQueryService>();
builder.Services.AddScoped<ProductCreationService>();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

builder.Services
    .AddAuthentication("Bearer")
    .AddJwtBearer();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ManageProducts", policy =>
        policy.RequireRole("InventoryStaff", "Admin"));

    options.AddPolicy("DeleteProducts", policy =>
        policy.RequireRole("Admin"));
});

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole();
//builder.Logging.AddSimpleConsole();

const int maxPageSize = 100;

int defaultPageSize = builder.Configuration
    .GetValue<int>("Pagination:DefaultPageSize", 10);

if (defaultPageSize < 1 || defaultPageSize > maxPageSize)
{
    throw new InvalidOperationException(
        $"Pagination:DefaultPageSize 必須介於 1 到 {maxPageSize}。");
}

WebApplication app = builder.Build();

ILogger requestLogger = app.Services
    .GetRequiredService<ILoggerFactory>()
    .CreateLogger("InventoryApi.Requests");

// 自訂 Request Logging Middleware
app.Use(async (context, next) =>
{
    //string requestId =
    //    Guid.NewGuid().ToString("N");

    string traceId =
        Activity.Current?.Id ??
        context.TraceIdentifier;

    context.Response.OnStarting(() =>
    {
        context.Response.Headers[
            "X-Request-Id"
        ] = traceId;

        return Task.CompletedTask;
    });

    Stopwatch timer = Stopwatch.StartNew();

    Console.WriteLine(
        $"[{traceId}] " +
        $"開始 {context.Request.Method} " +
        $"{context.Request.Path}"
    );

    await next(context);

    timer.Stop();

    requestLogger.LogInformation(
        "HTTP {Method} {Path} 回傳 {StatusCode}，耗時 {ElapsedMs} ms，RequestId {RequestId}，TraceId {TraceId}",
        context.Request.Method,
        context.Request.Path.Value,
        context.Response.StatusCode,
        timer.ElapsedMilliseconds,
        traceId,
        Activity.Current?.TraceId.ToString());
});

// 全域例外處理 Middleware
app.UseExceptionHandler(
    new ExceptionHandlerOptions
    {
        StatusCodeSelector = exception =>
            exception switch
            {
                BadHttpRequestException badRequest =>
                    badRequest.StatusCode,

                _ =>
                    StatusCodes
                        .Status500InternalServerError
            }
    }
);

app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        Message = "Inventory API 正在執行"
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapGet("/api/debug/error", ThrowTestException);
}

ProductEndpoints.Map(app, defaultPageSize, maxPageSize);
app.MapHealthChecks("/health/live");

app.Run();

static IResult ThrowTestException()
{
    throw new InvalidOperationException(
        "這是測試用例外"
    );
}

public partial class Program { }