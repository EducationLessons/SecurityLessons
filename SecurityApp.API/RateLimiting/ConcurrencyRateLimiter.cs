using Microsoft.AspNetCore.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Concurrency Rate Limiter
/// Limits the number of concurrent requests, not the rate.
/// Perfect for protecting resources with limited capacity.
/// </summary>
public static class ConcurrencyRateLimiter
{
    public const string PolicyName = "Concurrency";

    /// <summary>
    /// Configuration:
    /// - PermitLimit: 5 concurrent requests maximum
    /// - QueueLimit: 10 requests can wait in queue
    /// 
    /// Example:
    /// - Request 1-5: Processed immediately
    /// - Request 6-15: Wait in queue
    /// - Request 16+: Rejected (429 Too Many Requests)
    /// - When Request 1 completes, Request 6 starts processing
    /// 
    /// Use Case:
    /// - Database-heavy operations
    /// - File upload/download
    /// - Long-running processes
    /// - Resource-intensive operations
    /// </summary>
    public static void Configure(RateLimiterOptions rateLimiterOptions)
    {
        rateLimiterOptions.AddConcurrencyLimiter(PolicyName, options =>
        {
            options.PermitLimit = 5;
            options.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
            options.QueueLimit = 10;
        });
    }
}
