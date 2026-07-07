using ZenTekLabs.Products.Api.Contracts;
using ZenTekLabs.Products.Api.Services;

namespace ZenTekLabs.Products.Api.Tests;

public sealed class InMemoryProductRepositoryTests
{
    [Fact]
    public void GetAll_WhenColourIsSupplied_ReturnsMatchingProductsOnly()
    {
        var repository = new InMemoryProductRepository();
        repository.Create(new CreateProductRequest("Blue Jacket", "Blue", 42.50m));
        repository.Create(new CreateProductRequest("Red Jacket", "Red", 40m));
        repository.Create(new CreateProductRequest("Blue Hat", "blue", 15m));

        var products = repository.GetAll("BLUE");

        Assert.Equal(2, products.Count);
        Assert.All(products, product => Assert.Equal("Blue", product.Colour, ignoreCase: true));
    }
}
