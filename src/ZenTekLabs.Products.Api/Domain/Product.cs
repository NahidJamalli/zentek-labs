namespace ZenTekLabs.Products.Api.Domain;

public sealed record Product(Guid Id, string Name, string Colour, decimal Price, DateTimeOffset CreatedAt);
