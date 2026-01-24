using SecurityApp.API.Middleware;

namespace SecurityApp.API.Extensions;

public static class ApiKeyExtensions
{
    /// <summary>
    ///     Minimal API endpoint'ini veya grup'u API Key ile korur
    /// </summary>
    public static TBuilder RequireApiKey<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.WithMetadata(new RequireApiKeyAttribute());
    }
}