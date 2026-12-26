using Microsoft.AspNetCore.Antiforgery;

namespace Csrf.Shop;

public static class SameOriginExtensions
{
    // 7- The attribute makes the middleware check the request. The filter refuses it when the check has failed.
    public static RouteHandlerBuilder RequireSameOrigin(this RouteHandlerBuilder builder) => builder
        .WithMetadata(new RequireAntiforgeryTokenAttribute())
        .AddEndpointFilter(async (context, next) =>
            context.HttpContext.Features.Get<IAntiforgeryValidationFeature>() is { IsValid: true }
                ? await next(context)
                : Results.BadRequest("This request came from another site."));
}
