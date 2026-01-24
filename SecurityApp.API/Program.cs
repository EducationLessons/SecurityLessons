using System.Threading.RateLimiting;
using RateLimitingFixed = SecurityApp.API.RateLimiting.FixedWindowRateLimiter;
using RateLimitingSliding = SecurityApp.API.RateLimiting.SlidingWindowRateLimiter;
using RateLimitingToken = SecurityApp.API.RateLimiting.TokenBucketRateLimiter;
using RateLimitingConcurrency = SecurityApp.API.RateLimiting.ConcurrencyRateLimiter;
using RateLimitingPerUser = SecurityApp.API.RateLimiting.PerUserRateLimiter;
using RateLimitingChained = SecurityApp.API.RateLimiting.ChainedRateLimiter;
using RateLimitingTiered = SecurityApp.API.RateLimiting.TieredRateLimiter;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Configure Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    // Global rejection behavior
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
        }

        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            Error = "Too Many Requests",
            Message = "Rate limit exceeded. Please try again later.",
            RetryAfter = (int?)retryAfter.TotalSeconds ?? 60
        }, cancellationToken);
    };

    // Register all rate limiting policies
    RateLimitingFixed.Configure(options);
    RateLimitingSliding.Configure(options);
    RateLimitingToken.Configure(options);
    RateLimitingConcurrency.Configure(options);
    RateLimitingPerUser.Configure(options);
    RateLimitingChained.Configure(options);
    RateLimitingTiered.Configure(options);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRateLimiter();

// ============================================================================
// RATE LIMITING DEMO ENDPOINTS
// ============================================================================

// 1. Fixed Window Rate Limiter Demo
app.MapGet("/api/demo/fixed-window", () => new
{
    Strategy = "Fixed Window",
    Message = "10 requests per minute allowed",
    Timestamp = DateTime.UtcNow,
    Info = "Counter resets every minute at fixed intervals (e.g., 10:00, 10:01, 10:02)"
})
.RequireRateLimiting(RateLimitingFixed.PolicyName)
.WithName("FixedWindowDemo")
.WithOpenApi();

// 2. Sliding Window Rate Limiter Demo
app.MapGet("/api/demo/sliding-window", () => new
{
    Strategy = "Sliding Window",
    Message = "15 requests per minute allowed",
    Timestamp = DateTime.UtcNow,
    Info = "Smoother limits - considers requests from previous window segments"
})
.RequireRateLimiting(RateLimitingSliding.PolicyName)
.WithName("SlidingWindowDemo")
.WithOpenApi();

// 3. Token Bucket Rate Limiter Demo
app.MapGet("/api/demo/token-bucket", () => new
{
    Strategy = "Token Bucket",
    Message = "20 tokens available, refills 5 tokens every 10 seconds",
    Timestamp = DateTime.UtcNow,
    Info = "Allows bursts up to 20 requests, then gradual refill"
})
.RequireRateLimiting(RateLimitingToken.PolicyName)
.WithName("TokenBucketDemo")
.WithOpenApi();

// 4. Concurrency Rate Limiter Demo
app.MapGet("/api/demo/concurrency", async () =>
{
    // Simulate long-running operation
    await Task.Delay(2000);
    
    return new
    {
        Strategy = "Concurrency",
        Message = "Maximum 5 concurrent requests",
        Timestamp = DateTime.UtcNow,
        Info = "Limits simultaneous processing, not rate. Request held for 2 seconds."
    };
})
.RequireRateLimiting(RateLimitingConcurrency.PolicyName)
.WithName("ConcurrencyDemo")
.WithOpenApi();

// 5. Per-User Rate Limiter Demo
app.MapGet("/api/demo/per-user", (HttpContext context) => new
{
    Strategy = "Per-User (Partitioned)",
    Message = "30 requests per minute per IP address",
    YourIP = context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
    Timestamp = DateTime.UtcNow,
    Info = "Each user/IP has independent rate limit"
})
.RequireRateLimiting(RateLimitingPerUser.PolicyName)
.WithName("PerUserDemo")
.WithOpenApi();

// 6. Chained Rate Limiter Demo
app.MapGet("/api/demo/chained", async () =>
{
    await Task.Delay(1000);
    
    return new
    {
        Strategy = "Chained",
        Message = "Max 3 concurrent requests",
        Timestamp = DateTime.UtcNow,
        Info = "Multiple rate limiting strategies applied in sequence"
    };
})
.RequireRateLimiting(RateLimitingChained.PolicyName)
.WithName("ChainedDemo")
.WithOpenApi();

// 7. Tiered Rate Limiter Demo
app.MapGet("/api/demo/tiered", (HttpContext context) =>
{
    var tier = context.Request.Query["tier"].FirstOrDefault() ?? "bronze";
    
    var limits = tier.ToLower() switch
    {
        "bronze" => "10 requests/min",
        "silver" => "50 requests/min",
        "gold" => "200 requests/min",
        "platinum" => "1000 requests/min",
        _ => "10 requests/min (default)"
    };

    return new
    {
        Strategy = "Tiered",
        YourTier = tier,
        YourLimit = limits,
        Timestamp = DateTime.UtcNow,
        Info = "Add ?tier=silver or ?tier=gold to URL to test different tiers"
    };
})
.RequireRateLimiting(RateLimitingTiered.PolicyName)
.WithName("TieredDemo")
.WithOpenApi();

// ============================================================================
// INFO & COMPARISON ENDPOINTS
// ============================================================================

app.MapGet("/api/rate-limit/info", () => new
{
    Title = "Rate Limiting Strategies Comparison",
    Strategies = new[]
    {
        new
        {
            Name = "Fixed Window",
            Endpoint = "/api/demo/fixed-window",
            Limit = "10 requests per minute",
            Pros = "Simple, predictable, low memory usage",
            Cons = "Can have traffic bursts at window boundaries",
            UseCase = "APIs with consistent traffic, simple quotas"
        },
        new
        {
            Name = "Sliding Window",
            Endpoint = "/api/demo/sliding-window",
            Limit = "15 requests per minute",
            Pros = "Smoother than fixed window, prevents boundary bursts",
            Cons = "Slightly more complex, higher memory usage",
            UseCase = "Better traffic distribution, production APIs"
        },
        new
        {
            Name = "Token Bucket",
            Endpoint = "/api/demo/token-bucket",
            Limit = "20 tokens, refill 5 every 10 seconds",
            Pros = "Allows controlled bursts, flexible refill rate",
            Cons = "More complex to understand and configure",
            UseCase = "APIs needing burst tolerance, file uploads"
        },
        new
        {
            Name = "Concurrency",
            Endpoint = "/api/demo/concurrency",
            Limit = "5 concurrent requests",
            Pros = "Protects resources, prevents overload",
            Cons = "Doesn't limit rate, only simultaneous requests",
            UseCase = "Database-heavy operations, long-running tasks"
        },
        new
        {
            Name = "Per-User",
            Endpoint = "/api/demo/per-user",
            Limit = "30 requests per minute per IP",
            Pros = "Fair allocation, independent limits per user",
            Cons = "Higher memory usage (per user state)",
            UseCase = "Multi-tenant apps, public APIs"
        },
        new
        {
            Name = "Chained",
            Endpoint = "/api/demo/chained",
            Limit = "Multiple limiters combined",
            Pros = "Comprehensive protection, multiple constraints",
            Cons = "Complex configuration and debugging",
            UseCase = "Critical resources needing multiple protections"
        },
        new
        {
            Name = "Tiered",
            Endpoint = "/api/demo/tiered?tier=silver",
            Limit = "Varies by tier (10/50/200/1000 per min)",
            Pros = "Monetization-ready, fair pricing tiers",
            Cons = "Requires user tier management",
            UseCase = "SaaS products, freemium models"
        }
    }
})
.WithName("RateLimitInfo")
.WithOpenApi();

app.MapGet("/api/rate-limit/test-all", () => new
{
    Message = "Test all rate limiters",
    Instructions = new[]
    {
        "1. Run multiple requests to each endpoint",
        "2. Observe different behaviors:",
        "   - Fixed Window: Hard reset every minute",
        "   - Sliding Window: Smooth gradual limits",
        "   - Token Bucket: Allows initial burst, then throttles",
        "   - Concurrency: Limits only simultaneous requests",
        "   - Per-User: Try from different IPs/browsers",
        "   - Tiered: Try ?tier=bronze vs ?tier=gold"
    },
    Endpoints = new
    {
        FixedWindow = "/api/demo/fixed-window",
        SlidingWindow = "/api/demo/sliding-window",
        TokenBucket = "/api/demo/token-bucket",
        Concurrency = "/api/demo/concurrency",
        PerUser = "/api/demo/per-user",
        Chained = "/api/demo/chained",
        TieredBronze = "/api/demo/tiered?tier=bronze",
        TieredSilver = "/api/demo/tiered?tier=silver",
        TieredGold = "/api/demo/tiered?tier=gold"
    }
})
.WithName("TestAllRateLimiters")
.WithOpenApi();

app.Run();

