using System.ComponentModel.DataAnnotations;

namespace ZenTekLabs.Products.Api.Contracts;

public sealed record CreateProductRequest(
    [param: Required, StringLength(120, MinimumLength = 2)] string Name,
    [param: Required, StringLength(40, MinimumLength = 2)] string Colour,
    [param: Range(0.01, 999999.99)] decimal Price);
