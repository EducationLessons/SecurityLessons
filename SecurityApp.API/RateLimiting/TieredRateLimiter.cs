using System.Threading.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Tiered Rate Limiter
/// Different rate limits based on user tier/subscription level.
/// Simulates Bronze/Silver/Gold/Platinum tiers.
/// </summary>
public static class TieredRateLimiter
{
    public const string PolicyName = "Tiered";

    public enum Tier
    {
        Bronze,   // 10 requests/min
        Silver,   // 50 requests/min
        Gold,     // 200 requests/min
        Platinum  // 1000 requests/min
    }

    /// <summary>
    /// Configuration:
    /// - Bronze: 10 requests/min
    /// - Silver: 50 requests/min
    /// - Gold: 200 requests/min
    /// - Platinum: 1000 requests/min
    /// 
    /// Determined by:
    /// - Query parameter: ?tier=gold
    /// - Header: X-User-Tier: gold
    /// - Default: Bronze
    /// 
    /// Use Case:
    /// - SaaS applications with pricing tiers
    /// - Freemium models
    /// - Partner API integrations
    /// </summary>
    public static void Configure(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
    {
        options.AddPolicy(PolicyName, context =>
        {
            // Determine tier from query parameter or header
            var tierString = context.Request.Query["tier"].FirstOrDefault() 
                ?? context.Request.Headers["X-User-Tier"].FirstOrDefault() 
                ?? "bronze";

            var tier = Enum.TryParse<Tier>(tierString, true, out var parsedTier) 
                ? parsedTier 
                : Tier.Bronze;

            var limits = GetLimitsForTier(tier);

            return RateLimitPartition.GetFixedWindowLimiter(
                tier.ToString(), 
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = limits.PermitLimit,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = limits.QueueLimit,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                });
        });
    }

    private static (int PermitLimit, int QueueLimit) GetLimitsForTier(Tier tier)
    {
        return tier switch
        {
            Tier.Bronze => (10, 2),
            Tier.Silver => (50, 5),
            Tier.Gold => (200, 10),
            Tier.Platinum => (1000, 20),
            _ => (10, 2)
        };
    }
}
