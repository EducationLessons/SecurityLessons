using System.Security.Cryptography;
using System.Text;

namespace SecurityApp.API.Extensions;

public static class HttpContextExtensions
{
    public static string GetClientIpAddress(this HttpContext context)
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

    public static string GetUserAgent(this HttpContext context)
    {
        return context.Request.Headers.UserAgent.FirstOrDefault() ?? "unknown";
    }

    public static string GetClientIpAddressHash(this HttpContext context)
    {
        var ip = GetClientIpAddress(context);
        return ComputeSha256Hash(ip);
    }

    public static string GetUserAgentHash(this HttpContext context)
    {
        var userAgent = GetUserAgent(context);
        return ComputeSha256Hash(userAgent);
    }

    private static string ComputeSha256Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
