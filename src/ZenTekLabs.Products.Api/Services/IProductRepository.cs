using ZenTekLabs.Products.Api.Contracts;
using ZenTekLabs.Products.Api.Domain;

namespace ZenTekLabs.Products.Api.Services;

public interface IProductRepository
{
    Product Create(CreateProductRequest request);

    IReadOnlyCollection<Product> GetAll(string? colour = null);
}
