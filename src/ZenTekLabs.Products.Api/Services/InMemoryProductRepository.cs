using System.Collections.Concurrent;
using ZenTekLabs.Products.Api.Contracts;
using ZenTekLabs.Products.Api.Domain;

namespace ZenTekLabs.Products.Api.Services;

public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<Guid, Product> _products = new();

    public Product Create(CreateProductRequest request)
    {
        var product = new Product(
            Guid.NewGuid(),
            request.Name.Trim(),
            request.Colour.Trim(),
            request.Price,
            DateTimeOffset.UtcNow);

        _products[product.Id] = product;

        return product;
    }

    public IReadOnlyCollection<Product> GetAll(string? colour = null)
    {
        IEnumerable<Product> products = _products.Values.OrderBy(product => product.CreatedAt);

        if (!string.IsNullOrWhiteSpace(colour))
        {
            products = products.Where(product => string.Equals(product.Colour, colour.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(product => product.CreatedAt);
        }

        return products.ToArray();
    }
}
