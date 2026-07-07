using Microsoft.AspNetCore.Mvc;
using ZenTekLabs.Products.Api.Contracts;
using ZenTekLabs.Products.Api.Security;
using ZenTekLabs.Products.Api.Services;

namespace ZenTekLabs.Products.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ServiceFilter(typeof(ApiKeyAuthFilter))]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductRepository _products;

    public ProductsController(IProductRepository products)
    {
        _products = products;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<ProductResponse> Create(CreateProductRequest request)
    {
        var product = _products.Create(request);

        return Created($"/api/products/{product.Id}", ProductResponse.From(product));
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IReadOnlyCollection<ProductResponse>> GetAll([FromQuery] string? colour)
    {
        var products = _products.GetAll(colour)
            .Select(ProductResponse.From)
            .ToArray();

        return Ok(products);
    }
}
