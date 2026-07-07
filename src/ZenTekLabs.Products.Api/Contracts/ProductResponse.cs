using ZenTekLabs.Products.Api.Domain;

namespace ZenTekLabs.Products.Api.Contracts;

public sealed record ProductResponse(Guid Id, string Name, string Colour, decimal Price, DateTimeOffset CreatedAt)
{
    public static ProductResponse From(Product product)
    {
        return new ProductResponse(product.Id, product.Name, product.Colour, product.Price, product.CreatedAt);
    }
}
