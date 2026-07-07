using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ZenTekLabs.Products.Api.Security;

public sealed class ApiKeyAuthFilter : IAsyncAuthorizationFilter
{
    public const string HeaderName = "X-Api-Key";
    private const string DefaultApiKey = "dev-products-api-key";

    private readonly IConfiguration _configuration;

    public ApiKeyAuthFilter(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var expectedApiKey = _configuration["ProductsApi:ApiKey"] ?? DefaultApiKey;

        if (!context.HttpContext.Request.Headers.TryGetValue(HeaderName, out var suppliedApiKey) ||
            suppliedApiKey.Count != 1 ||
            !string.Equals(suppliedApiKey[0], expectedApiKey, StringComparison.Ordinal))
        {
            context.Result = new UnauthorizedObjectResult(new { error = "A valid API key is required." });
        }

        return Task.CompletedTask;
    }
}
