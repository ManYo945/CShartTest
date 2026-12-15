using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace InventoryApi.Tests;

public sealed class ProductStatusTests : IDisposable
{
    private const string Item = "/api/products/P001";
    private const string Status = Item + "/status";
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ProductStatusTests()
    {
        // 每個測試使用獨立的商品資料與簽章金鑰，沿用 API 的角色政策。
        var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
                services.PostConfigure<JwtBearerOptions>("Bearer", options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidIssuer = "inventory-tests",
                        ValidAudience = "inventory-api",
                        IssuerSigningKey = key,
                        RoleClaimType = "role"
                    };
                    options.MapInboundClaims = false;
                })));

        _client = _factory.CreateClient();
        SigningKey = key;
    }

    private SecurityKey SigningKey { get; }

    private void SignIn(string role)
    {
        string token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "inventory-tests",
            Audience = "inventory-api",
            Claims = new Dictionary<string, object> { ["role"] = role },
            Expires = DateTime.UtcNow.AddMinutes(5),
            SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256)
        });
        _client.DefaultRequestHeaders.Authorization = new("Bearer", token);
    }

    [Theory]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    [InlineData("Viewer", HttpStatusCode.Forbidden)]
    [InlineData("InventoryStaff", HttpStatusCode.OK)]
    [InlineData("Admin", HttpStatusCode.OK)]
    public async Task PatchStatus_EnforcesRoles(string? role, HttpStatusCode expected)
    {
        if (role != null) SignIn(role);
        using var response = await _client.PatchAsJsonAsync(Status, new { isActive = false });
        Assert.Equal(expected, response.StatusCode);
        var product = await _client.GetFromJsonAsync<Product>(Item);
        Assert.Equal(expected != HttpStatusCode.OK, product!.IsActive);
    }

    [Fact]
    public async Task InactiveProduct_IsFilteredBeforeCountingAndPaging()
    {
        SignIn("InventoryStaff");
        using var response = await _client.PatchAsJsonAsync(Status, new { isActive = false });
        response.EnsureSuccessStatusCode();

        var page = await _client.GetFromJsonAsync<ProductPage>("/api/products?pageSize=1");
        Assert.Equal(2, page!.TotalCount);
        Assert.Equal("P002", Assert.Single(page.Items).Id);

        var all = await _client.GetFromJsonAsync<ProductPage>("/api/products?includeInactive=true");
        Assert.Equal(3, all!.TotalCount);
        Assert.Contains(all.Items, p => p.Id == "P001" && !p.IsActive);
    }

    [Fact]
    public async Task RepeatedDeactivation_ThenPut_KeepsStatusUntilReactivated()
    {
        SignIn("Admin");
        for (int i = 0; i < 2; i++)
        {
            using var response = await _client.PatchAsJsonAsync(Status, new { isActive = false });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var product = await response.Content.ReadFromJsonAsync<Product>();
            Assert.False(product!.IsActive);
            Assert.Equal("十字螺絲起子", product.Description);
        }

        using var put = await _client.PutAsJsonAsync(Item, new { name = "新版", price = 180, stock = 7 });
        put.EnsureSuccessStatusCode();
        var updated = await _client.GetFromJsonAsync<Product>(Item);
        Assert.False(updated!.IsActive);
        Assert.Equal(180m, updated.Price);

        using var restore = await _client.PatchAsJsonAsync(Status, new { isActive = true });
        Assert.Equal(HttpStatusCode.OK, restore.StatusCode);
        var page = await _client.GetFromJsonAsync<ProductPage>("/api/products");
        Assert.Contains(page!.Items, p => p.Id == "P001" && p.IsActive && p.Stock == 7);
    }

    [Fact]
    public async Task MissingStatus_ReturnsFieldError_WithoutChangingProduct()
    {
        SignIn("InventoryStaff");
        using var response = await _client.PatchAsJsonAsync(Status, new { });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        Assert.True(body.GetProperty("errors").TryGetProperty("IsActive", out _));
        Assert.True((await _client.GetFromJsonAsync<Product>(Item))!.IsActive);
    }

    [Fact]
    public async Task UnknownProduct_ReturnsNotFound()
    {
        SignIn("Admin");
        using var response = await _client.PatchAsJsonAsync(
            "/api/products/P999/status", new { isActive = false });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}
