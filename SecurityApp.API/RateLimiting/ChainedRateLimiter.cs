using System.Threading.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Chained Rate Limiter
/// Applies multiple rate limiting strategies in sequence.
/// All limiters must allow the request for it to proceed.
/// </summary>
public static class ChainedRateLimiter
{
    public const string PolicyName = "Chained";

    /// <summary>
    /// Configuration:
    /// 1. Concurrency Limit: Max 3 concurrent requests
    /// 2. Token Bucket: Max 10 tokens, refill 2 per 5 seconds
    /// 
    /// Both conditions must be satisfied:
    /// - Must have available concurrency slot (?3 concurrent)
    /// - Must have available token
    /// 
    /// Example:
    /// - Request 1-3: Pass both checks ? Allowed
    /// - Request 4: Fails concurrency check ? Rejected
    /// - When Request 1 completes AND tokens available ? Request 4 proceeds
    /// 
    /// Use Case:
    /// - Protect critical resources with multiple constraints
    /// - Combine burst protection with concurrency limits
    /// </summary>
    public static void Configure(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
    {
        options.AddPolicy(PolicyName, context =>
        {
            return RateLimitPartition.GetConcurrencyLimiter("chained", _ =>
            {
                // First limiter: Concurrency
                return new ConcurrencyLimiterOptions
                {
                    PermitLimit = 3,
                    QueueLimit = 2,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                };
            });
        });

        // Note: For true chaining, you'd need to implement a custom PartitionedRateLimiter
        // This is a simplified version showing the concept
    }
}
