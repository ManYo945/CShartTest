using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace InventoryApi.Tests;

public class ProductListTests
{
    [Fact]
    public async Task GetProducts_SecondPage_KeepsTotalCountBeforePaging()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            "/api/products?stockBelow=10&sort=price_asc&page=2&pageSize=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        JsonElement body = json.RootElement;
        JsonElement items = body.GetProperty("items");

        Assert.Equal(3, body.GetProperty("totalCount").GetInt32());
        Assert.Equal(1, items.GetArrayLength());
        Assert.Equal("P002", items[0].GetProperty("id").GetString());
    }

    [Fact]
    public async Task GetProducts_InvalidPageAndSort_ReturnsBothErrors()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            "/api/products?page=0&sort=name");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        JsonElement errors = json.RootElement.GetProperty("errors");

        Assert.True(errors.TryGetProperty("page", out _));
        Assert.True(errors.TryGetProperty("sort", out _));
    }
}