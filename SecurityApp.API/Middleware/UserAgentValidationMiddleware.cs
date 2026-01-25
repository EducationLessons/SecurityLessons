using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SecurityApp.API.Middleware;

public class UserAgentValidationMiddleware
{
    private readonly RequestDelegate _next;

    public UserAgentValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var tokenUserAgentHashClaim = context.User.FindFirst("user_agent_hash")?.Value;

            if (!string.IsNullOrEmpty(tokenUserAgentHashClaim))
            {
                var currentUserAgent = GetUserAgent(context);
                var currentUserAgentHash = ComputeSha256Hash(currentUserAgent);

                if (tokenUserAgentHashClaim != currentUserAgentHash)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        Message = "User-Agent mismatch. Token was issued for a different browser or device."
                    });
                    return;
                }
            }
        }

        await _next(context);
    }

    private static string GetUserAgent(HttpContext context)
    {
        return context.Request.Headers.UserAgent.FirstOrDefault() ?? "unknown";
    }

    private static string ComputeSha256Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
