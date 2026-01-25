using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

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
            var tokenIpHashClaim = context.User.FindFirst("client_ip_hash")?.Value;

            if (!string.IsNullOrEmpty(tokenIpHashClaim))
            {
                var currentIp = GetClientIpAddress(context);
                var currentIpHash = ComputeSha256Hash(currentIp);

                if (tokenIpHashClaim != currentIpHash)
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

    private static string ComputeSha256Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
