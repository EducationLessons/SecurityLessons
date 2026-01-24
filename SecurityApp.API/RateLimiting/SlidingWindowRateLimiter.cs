using Microsoft.AspNetCore.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Sliding Window Rate Limiter
/// Smoother rate limiting that considers requests from previous window.
/// Better for preventing traffic bursts at window boundaries.
/// </summary>
public static class SlidingWindowRateLimiter
{
    public const string PolicyName = "SlidingWindow";

    /// <summary>
    /// Configuration:
    /// - Window: 1 minute
    /// - PermitLimit: 15 requests per window
    /// - SegmentsPerWindow: 6 (10-second segments)
    /// 
    /// Example:
    /// If you made 10 requests in the last 30 seconds of previous window,
    /// you can only make 5 more in the first 30 seconds of current window.
    /// 
    /// Formula: Available = PermitLimit - (PreviousWindowCount × OverlapPercentage + CurrentWindowCount)
    /// </summary>
    public static void Configure(RateLimiterOptions rateLimiterOptions)
    {
        rateLimiterOptions.AddSlidingWindowLimiter(PolicyName, options =>
        {
            options.PermitLimit = 15;
            options.Window = TimeSpan.FromMinutes(1);
            options.SegmentsPerWindow = 6; // Divide window into 6 segments (10 seconds each)
            options.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
            options.QueueLimit = 3;
        });
    }
}
