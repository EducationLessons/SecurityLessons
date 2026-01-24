using System.Threading.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Per-User Partitioned Rate Limiter
/// Different rate limits per user/IP address.
/// Each user gets their own independent rate limit bucket.
/// </summary>
public static class PerUserRateLimiter
{
    public const string PolicyName = "PerUser";

    /// <summary>
    /// Configuration:
    /// - Each user gets 30 requests per minute
    /// - Partitioned by IP address
    /// 
    /// Example:
    /// - User A (IP: 192.168.1.1): 30 requests/min
    /// - User B (IP: 192.168.1.2): 30 requests/min
    /// - They don't affect each other's limits
    /// 
    /// Use Case:
    /// - Multi-tenant applications
    /// - Public APIs with per-user limits
    /// - Fair resource allocation
    /// </summary>
    public static void Configure(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
    {
        options.AddPolicy(PolicyName, context =>
        {
            // Get user identifier (IP address or User ID)
            var userIdentifier = context.Connection.RemoteIpAddress?.ToString() ?? "anonymous";

            return RateLimitPartition.GetFixedWindowLimiter(userIdentifier, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 30,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 5
            });
        });
    }
}
