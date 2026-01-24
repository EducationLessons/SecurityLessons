namespace SecurityApp.API.Middleware;

public class ApiKeyAuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
{
    private const string DefaultHeaderName = "X-API-Key";

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var requiresApiKey = endpoint?.Metadata.GetMetadata<RequireApiKeyAttribute>() != null;

        if (!requiresApiKey)
        {
            await next(context);
            return;
        }

        var headerName = configuration["ApiKey:HeaderName"] ?? DefaultHeaderName;

        if (!context.Request.Headers.TryGetValue(headerName, out var extractedApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "API Key is missing" });
            return;
        }

        var validApiKeys = configuration.GetSection("ApiKey:ValidApiKeys").Get<string[]>() ?? [];

        if (!validApiKeys.Contains(extractedApiKey.ToString()))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid API Key" });
            return;
        }

        await next(context);
    }
}