using Microsoft.AspNetCore.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Token Bucket Rate Limiter
/// Allows burst of traffic up to token limit, then refills tokens at a fixed rate.
/// Good for APIs that need to allow occasional bursts.
/// </summary>
public static class TokenBucketRateLimiter
{
    public const string PolicyName = "TokenBucket";

    /// <summary>
    /// Configuration:
    /// - TokenLimit: 20 tokens (max burst size)
    /// - TokensPerPeriod: 5 tokens added per period
    /// - ReplenishmentPeriod: 10 seconds
    /// 
    /// Example:
    /// - Start with 20 tokens
    /// - Make 20 requests instantly (uses all tokens)
    /// - After 10 seconds, get 5 new tokens
    /// - After 20 seconds, get 5 more tokens (total 10)
    /// - After 40 seconds, back to 20 tokens
    /// 
    /// Use Case: APIs where users need occasional burst access
    /// </summary>
    public static void Configure(RateLimiterOptions rateLimiterOptions)
    {
        rateLimiterOptions.AddTokenBucketLimiter(PolicyName, options =>
        {
            options.TokenLimit = 20;
            options.TokensPerPeriod = 5;
            options.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
            options.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
            options.QueueLimit = 5;
            options.AutoReplenishment = true;
        });
    }
}
