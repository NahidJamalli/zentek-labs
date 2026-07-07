using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ZenTekLabs.Products.Api.Contracts;
using ZenTekLabs.Products.Api.Security;

namespace ZenTekLabs.Products.Api.Tests;

public sealed class ProductsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string ApiKey = "dev-products-api-key";
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_ReturnsOkWithoutAuthentication()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Products_RejectsMissingApiKey()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Products_CanCreateAndFilterByColour()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(ApiKeyAuthFilter.HeaderName, ApiKey);

        var blueCreate = await client.PostAsJsonAsync("/api/products", new CreateProductRequest("Blue Chair", "Blue", 35m));
        var greenCreate = await client.PostAsJsonAsync("/api/products", new CreateProductRequest("Green Chair", "Green", 39m));

        Assert.Equal(HttpStatusCode.Created, blueCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, greenCreate.StatusCode);

        var blueProducts = await client.GetFromJsonAsync<ProductResponse[]>("/api/products?colour=blue");

        Assert.NotNull(blueProducts);
        var product = Assert.Single(blueProducts!);
        Assert.Equal("Blue Chair", product.Name);
        Assert.Equal("Blue", product.Colour);
    }
}
