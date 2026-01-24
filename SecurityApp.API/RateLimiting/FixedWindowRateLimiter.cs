using Microsoft.AspNetCore.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Fixed Window Rate Limiter
/// Allows a fixed number of requests in a fixed time window.
/// Example: 10 requests per minute
/// </summary>
public static class FixedWindowRateLimiter
{
    public const string PolicyName = "FixedWindow";

    /// <summary>
    /// Configuration:
    /// - Window: 1 minute
    /// - PermitLimit: 10 requests per window
    /// - QueueLimit: 2 queued requests
    /// 
    /// Example Timeline:
    /// 00:00 - 01:00 ? 10 requests allowed
    /// 01:00 - 02:00 ? Counter resets, 10 new requests allowed
    /// </summary>
    public static void Configure(RateLimiterOptions rateLimiterOptions)
    {
        rateLimiterOptions.AddFixedWindowLimiter(PolicyName, options =>
        {
            options.PermitLimit = 10;
            options.Window = TimeSpan.FromMinutes(1);
            options.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
            options.QueueLimit = 2;
        });
    }
}
