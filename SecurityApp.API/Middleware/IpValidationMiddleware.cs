using System.Security.Claims;

namespace SecurityApp.API.Middleware;

public class IpValidationMiddleware
{
    private readonly RequestDelegate _next;

    public IpValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var tokenIpClaim = context.User.FindFirst("client_ip")?.Value;

            if (!string.IsNullOrEmpty(tokenIpClaim))
            {
                var currentIp = GetClientIpAddress(context);

                if (tokenIpClaim != currentIp)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        Message = "IP address mismatch. Token was issued for a different IP address."
                    });
                    return;
                }
            }
        }

        await _next(context);
    }

    private static string GetClientIpAddress(HttpContext context)
    {
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            return forwardedFor.Split(',')[0].Trim();
        }

        var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(realIp))
        {
            return realIp;
        }

        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
