# Tiered Rate Limiting Strategy

**Series:** Mastering API Rate Limiting in ASP.NET Core 10  
**Part:** 8 of 10  
**Difficulty:** Intermediate  
**Reading Time:** 17 minutes

---

## Table of Contents

1. [Introduction](#introduction)
2. [How It Works](#how-it-works)
3. [Implementation](#implementation)
4. [Monetization Models](#monetization-models)
5. [Dynamic Tier Assignment](#dynamic-tier-assignment)
6. [Real-World Examples](#real-world-examples)
7. [When to Use](#when-to-use)
8. [Complete Example](#complete-example)

---

## Introduction

Tiered Rate Limiting applies **different limits based on user subscription or customer tier**. This is the foundation of API monetization and freemium models.

**The Business Case:**

```
Same API, Different Limits:

Free Tier:       10 requests/minute   ? $0/month
Basic Tier:      50 requests/minute   ? $29/month
Pro Tier:       200 requests/minute   ? $99/month
Enterprise:   1,000 requests/minute   ? $499/month

Result: Clear value proposition + revenue!
```

### Why Tiered Limiting?

- ? **Monetization** - Direct path to revenue
- ? **Fair differentiation** - Clear value tiers
- ? **Encourages upgrades** - Users see the benefit
- ? **Flexible pricing** - Easy to add new tiers

### Related Articles

- **Previous:** [Chained Strategy](07_Chained_Strategy.md)
- **Next:** [Comparison & Selection Guide](09_Comparison_Selection.md)
- **Compare:** [All Strategies](09_Comparison_Selection.md)

---

## How It Works

### Tier Resolution

```
Request Flow:

Request arrives
    ?
Extract tier identifier
?? Query parameter: ?tier=pro
?? HTTP header: X-User-Tier: pro
?? JWT claim: subscription_tier: pro
?? Database lookup: user_id ? tier

    ?
Determine limits for tier
?? Free: 10/min
?? Basic: 50/min
?? Pro: 200/min
?? Enterprise: 1000/min

    ?
Apply appropriate limiter
```

### Tier Mapping

```
Tier Configuration:

???????????????????????????????????????
?  Tier   ? Limit ?  Queue ?  Window  ?
???????????????????????????????????????
? Free    ?    10 ?      2 ?  1 min   ?
? Basic   ?    50 ?      5 ?  1 min   ?
? Pro     ?   200 ?     10 ?  1 min   ?
? Enterprise? 1000?     20 ?  1 min   ?
???????????????????????????????????????
```

---

## Implementation

### Complete C# Implementation

```csharp
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Tiered Rate Limiter
/// Different rate limits based on user subscription tier.
/// Foundation for API monetization and freemium models.
/// </summary>
public static class TieredRateLimiter
{
    public const string PolicyName = "Tiered";

    public enum Tier
    {
        Free,       // 10 requests/min
        Basic,      // 50 requests/min
        Pro,        // 200 requests/min
        Enterprise  // 1000 requests/min
    }

    /// <summary>
    /// Configuration:
    /// - Free: 10 requests/minute (trial users)
    /// - Basic: 50 requests/minute ($29/month)
    /// - Pro: 200 requests/minute ($99/month)
    /// - Enterprise: 1000 requests/minute ($499/month)
    /// 
    /// Tier determined by:
    /// 1. Query parameter: ?tier=pro
    /// 2. HTTP header: X-User-Tier: pro
    /// 3. Default: Free
    /// </summary>
    public static void Configure(RateLimiterOptions options)
    {
        options.AddPolicy(PolicyName, httpContext =>
        {
            // Determine tier from various sources
            var tierString = httpContext.Request.Query["tier"].FirstOrDefault() 
                ?? httpContext.Request.Headers["X-User-Tier"].FirstOrDefault() 
                ?? httpContext.User.FindFirst("subscription_tier")?.Value
                ?? "free";

            var tier = Enum.TryParse<Tier>(tierString, true, out var parsedTier) 
                ? parsedTier 
                : Tier.Free;

            var limits = GetLimitsForTier(tier);

            // Create partitioned limiter (per-tier, shared among tier users)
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
            Tier.Free => (10, 2),
            Tier.Basic => (50, 5),
            Tier.Pro => (200, 10),
            Tier.Enterprise => (1000, 20),
            _ => (10, 2)
        };
    }
}
```

### Registration

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options =>
{
    // Register Tiered Limiter
    TieredRateLimiter.Configure(options);
    
    // Custom rejection response with upgrade hint
    options.OnRejected = async (context, cancellationToken) =>
    {
        var tier = context.HttpContext.Request.Query["tier"].FirstOrDefault() ?? "free";
        
        context.HttpContext.Response.StatusCode = 429;
        
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            error = "rate_limit_exceeded",
            message = $"Rate limit exceeded for {tier} tier",
            current_tier = tier,
            current_limit = GetLimitForTier(tier),
            upgrade_options = new[]
            {
                new { tier = "basic", limit = 50, price = "$29/month" },
                new { tier = "pro", limit = 200, price = "$99/month" },
                new { tier = "enterprise", limit = 1000, price = "$499/month" }
            },
            upgrade_url = "https://example.com/pricing"
        }, cancellationToken);
    };
});

var app = builder.Build();
app.UseRateLimiter();

// Apply to API endpoints
app.MapGet("/api/data", () => new { data = "value" })
   .RequireRateLimiting(TieredRateLimiter.PolicyName);

app.Run();
```

---

## Monetization Models

### Model 1: Simple Freemium

```csharp
public enum SimpleTier
{
    Free,      // 100 requests/day
    Paid       // 10,000 requests/day
}

public static (int PermitLimit, TimeSpan Window) GetLimits(SimpleTier tier)
{
    return tier switch
    {
        SimpleTier.Free => (100, TimeSpan.FromDays(1)),
        SimpleTier.Paid => (10000, TimeSpan.FromDays(1)),
        _ => (100, TimeSpan.FromDays(1))
    };
}

// Use case: Binary choice (free vs paid)
// Examples: Stripe, SendGrid, Twilio
```

### Model 2: Multi-Tier SaaS

```csharp
public enum SaaSTier
{
    Free,          // 10 req/min
    Starter,       // 50 req/min   - $19/month
    Professional,  // 200 req/min  - $79/month
    Business,      // 1000 req/min - $299/month
    Enterprise     // Custom       - Custom pricing
}

// Use case: Multiple pricing tiers
// Examples: GitHub, Mailchimp, Postman
```

### Model 3: Usage-Based Pricing

```csharp
public class UsageTier
{
    public required string Name { get; init; }
    public int RequestsIncluded { get; init; }
    public decimal PricePerMonth { get; init; }
    public decimal PricePerExtraRequest { get; init; }
}

public static readonly UsageTier[] UsageTiers =
[
    new() { Name = "Starter", RequestsIncluded = 10000, PricePerMonth = 0, PricePerExtraRequest = 0.001m },
    new() { Name = "Growth", RequestsIncluded = 100000, PricePerMonth = 49, PricePerExtraRequest = 0.0005m },
    new() { Name = "Scale", RequestsIncluded = 1000000, PricePerMonth = 199, PricePerExtraRequest = 0.0002m }
];

// Use case: Pay for what you use
// Examples: AWS API Gateway, Google Maps API
```

### Model 4: Feature-Based Tiers

```csharp
public class FeatureTier
{
    public required string Name { get; init; }
    public int RateLimit { get; init; }
    public string[] Features { get; init; } = [];
}

public static readonly FeatureTier[] FeatureTiers =
[
    new()
    {
        Name = "Free",
        RateLimit = 10,
        Features = ["Basic API", "Community Support"]
    },
    new()
    {
        Name = "Pro",
        RateLimit = 200,
        Features = ["Basic API", "Premium API", "Email Support", "Analytics"]
    },
    new()
    {
        Name = "Enterprise",
        RateLimit = 10000,
        Features = ["All APIs", "Priority Support", "Custom Integration", "SLA"]
    }
];

// Use case: Differentiate by features + rate limits
// Examples: Salesforce, HubSpot
```

---

## Dynamic Tier Assignment

### From JWT Claims

```csharp
public static void ConfigureJWT(RateLimiterOptions options)
{
    options.AddPolicy("jwt-tier", httpContext =>
    {
        // Read tier from JWT token
        var tier = httpContext.User.FindFirst("subscription_tier")?.Value ?? "free";
        var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "anonymous";
        
        var limit = tier.ToLower() switch
        {
            "free" => 10,
            "basic" => 50,
            "pro" => 200,
            "enterprise" => 1000,
            _ => 10
        };
        
        // Per-user partition with tier-based limit
        return RateLimitPartition.GetFixedWindowLimiter(
            userId,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limit,
                Window = TimeSpan.FromMinutes(1)
            });
    });
}

// JWT Payload Example:
// {
//   "sub": "user123",
//   "subscription_tier": "pro",
//   "exp": 1735689600
// }
```

### From Database

```csharp
public static void ConfigureDatabase(RateLimiterOptions options, IServiceProvider services)
{
    options.AddPolicy("db-tier", async httpContext =>
    {
        var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (userId == null)
        {
            return RateLimitPartition.GetFixedWindowLimiter(
                "anonymous",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) });
        }
        
        // Lookup user's tier from database
        var dbContext = httpContext.RequestServices.GetRequiredService<AppDbContext>();
        var user = await dbContext.Users
            .Where(u => u.Id == userId)
            .Select(u => new { u.SubscriptionTier, u.Id })
            .FirstOrDefaultAsync();
        
        var limit = user?.SubscriptionTier switch
        {
            "Free" => 10,
            "Basic" => 50,
            "Pro" => 200,
            "Enterprise" => 1000,
            _ => 10
        };
        
        return RateLimitPartition.GetFixedWindowLimiter(
            userId,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limit,
                Window = TimeSpan.FromMinutes(1)
            });
    });
}
```

### From API Key

```csharp
public static void ConfigureAPIKey(RateLimiterOptions options)
{
    options.AddPolicy("api-key-tier", httpContext =>
    {
        var apiKey = httpContext.Request.Headers["X-API-Key"].FirstOrDefault() ?? "no-key";
        
        // Lookup API key in cache/database
        var tierInfo = LookupAPIKey(apiKey);
        
        return RateLimitPartition.GetTokenBucketLimiter(
            apiKey,
            _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = tierInfo.BurstSize,
                TokensPerPeriod = tierInfo.RefillRate,
                ReplenishmentPeriod = TimeSpan.FromSeconds(10),
                AutoReplenishment = true
            });
    });
}

private record APIKeyTier(int BurstSize, int RefillRate);

private static APIKeyTier LookupAPIKey(string apiKey)
{
    // In production: Query database or Redis
    return apiKey switch
    {
        var k when k.StartsWith("free_") => new(10, 2),
        var k when k.StartsWith("basic_") => new(50, 10),
        var k when k.StartsWith("pro_") => new(200, 50),
        var k when k.StartsWith("ent_") => new(1000, 200),
        _ => new(10, 2)
    };
}
```

---

## Real-World Examples

### Example 1: Weather API

```csharp
// Scenario: Weather data API with tiered pricing

public static void ConfigureWeatherAPI(RateLimiterOptions options)
{
    options.AddPolicy("weather-api", httpContext =>
    {
        var apiKey = httpContext.Request.Headers["X-API-Key"].FirstOrDefault() ?? "no-key";
        var tier = DetermineWeatherTier(apiKey);
        
        var (limit, window) = tier switch
        {
            "free" => (60, TimeSpan.FromHours(1)),        // 60/hour
            "developer" => (1000, TimeSpan.FromHours(1)), // 1K/hour
            "business" => (10000, TimeSpan.FromHours(1)), // 10K/hour
            "enterprise" => (100000, TimeSpan.FromHours(1)), // 100K/hour
            _ => (60, TimeSpan.FromHours(1))
        };
        
        return RateLimitPartition.GetSlidingWindowLimiter(
            apiKey,
            _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = limit,
                Window = window,
                SegmentsPerWindow = 12
            });
    });
}

app.MapGet("/api/weather/{city}", async (string city, string apiKey) =>
{
    var weatherData = await _weatherService.GetAsync(city);
    return Results.Ok(weatherData);
})
.RequireRateLimiting("weather-api");
```

### Example 2: Image Processing SaaS

```csharp
// Scenario: Image resize/optimize service

public static void ConfigureImageAPI(RateLimiterOptions options)
{
    options.AddPolicy("image-processing", httpContext =>
    {
        var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "anonymous";
        var plan = httpContext.User.FindFirst("plan")?.Value ?? "free";
        
        // Different limits for different operations
        var endpoint = httpContext.Request.Path.Value;
        var (limit, concurrent) = (plan, endpoint) switch
        {
            ("free", _) => (10, 1),               // 10 images, 1 concurrent
            ("basic", "/api/resize") => (100, 3), // 100 images, 3 concurrent
            ("basic", "/api/optimize") => (50, 2),
            ("pro", "/api/resize") => (1000, 10),
            ("pro", "/api/optimize") => (500, 5),
            ("enterprise", _) => (10000, 50),
            _ => (10, 1)
        };
        
        return RateLimitPartition.GetConcurrencyLimiter(
            $"{userId}:{endpoint}",
            _ => new ConcurrencyLimiterOptions
            {
                PermitLimit = concurrent,
                QueueLimit = limit
            });
    });
}
```

### Example 3: Email Sending Service

```csharp
// Scenario: Transactional email API

public static void ConfigureEmailAPI(RateLimiterOptions options)
{
    options.AddPolicy("email-service", httpContext =>
    {
        var customerId = httpContext.User.FindFirst("customer_id")?.Value ?? "unknown";
        var subscription = httpContext.User.FindFirst("subscription")?.Value ?? "free";
        
        var (daily, hourly) = subscription switch
        {
            "free" => (100, 10),
            "starter" => (1000, 100),
            "growth" => (10000, 1000),
            "scale" => (100000, 10000),
            _ => (100, 10)
        };
        
        // Use daily limit (longer window)
        return RateLimitPartition.GetFixedWindowLimiter(
            customerId,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = daily,
                Window = TimeSpan.FromDays(1)
            });
    });
}

app.MapPost("/api/email/send", async (EmailRequest request) =>
{
    await _emailService.SendAsync(request);
    return Results.Ok(new { sent = true });
})
.RequireAuthorization()
.RequireRateLimiting("email-service");
```

---

## When to Use

### ? Perfect For

#### 1. SaaS Platforms
```csharp
// Different plans with clear value
app.MapGet("/api/data", GetData)
   .RequireRateLimiting("Tiered");
```

#### 2. API Marketplaces
```csharp
// Freemium model
app.MapGet("/api/public/search", Search)
   .RequireRateLimiting("Tiered");
```

#### 3. B2B Services
```csharp
// Enterprise vs SMB pricing
app.MapPost("/api/process", Process)
   .RequireRateLimiting("Tiered");
```

#### 4. Freemium Products
```csharp
// Free trial with upgrade path
app.MapGet("/api/features", GetFeatures)
   .RequireRateLimiting("Tiered");
```

### ? Avoid When

#### 1. Internal APIs
```csharp
// All users same tier
app.MapGet("/internal/data", GetData)
   .RequireRateLimiting("FixedWindow");  // Simpler
```

#### 2. Single-Tenant
```csharp
// No differentiation needed
app.MapGet("/api/data", GetData)
   .RequireRateLimiting("SlidingWindow");
```

#### 3. Non-Monetized Services
```csharp
// No business model
app.MapGet("/api/free/data", GetData)
   .RequireRateLimiting("PerUser");  // Fair allocation enough
```

---

## Complete Example

### Full Production Setup

```csharp
// Program.cs
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    // Tiered rate limiting by subscription
    options.AddPolicy("subscription-tier", httpContext =>
    {
        var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "anonymous";
        var tier = httpContext.User.FindFirst("subscription_tier")?.Value ?? "free";
        
        var (limit, window, queue) = tier.ToLower() switch
        {
            "free" => (100, TimeSpan.FromDays(1), 5),
            "basic" => (1000, TimeSpan.FromDays(1), 20),
            "pro" => (10000, TimeSpan.FromDays(1), 50),
            "enterprise" => (100000, TimeSpan.FromDays(1), 200),
            _ => (100, TimeSpan.FromDays(1), 5)
        };
        
        return RateLimitPartition.GetSlidingWindowLimiter(
            userId,
            _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = limit,
                Window = window,
                SegmentsPerWindow = 24,  // Hourly segments
                QueueLimit = queue
            });
    });
    
    // Enhanced rejection with upgrade prompts
    options.OnRejected = async (context, ct) =>
    {
        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
        var tier = context.HttpContext.User.FindFirst("subscription_tier")?.Value ?? "free";
        var userId = context.HttpContext.User.Identity?.Name ?? "anonymous";
        
        logger.LogWarning("Rate limit exceeded: User={User}, Tier={Tier}", userId, tier);
        
        context.HttpContext.Response.StatusCode = 429;
        
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = 
                ((int)retryAfter.TotalSeconds).ToString();
        }
        
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            error = "rate_limit_exceeded",
            message = $"Daily rate limit exceeded for {tier} tier",
            current_tier = tier,
            limits = new
            {
                free = new { limit = 100, price = "$0" },
                basic = new { limit = 1000, price = "$29/month" },
                pro = new { limit = 10000, price = "$99/month" },
                enterprise = new { limit = 100000, price = "Custom" }
            },
            upgrade_url = "https://example.com/pricing",
            retry_after_seconds = (int?)retryAfter?.TotalSeconds
        }, ct);
    };
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

// API endpoints with tiered limits
app.MapGet("/api/data", () => new { data = "value" })
   .RequireAuthorization()
   .RequireRateLimiting("subscription-tier");

app.MapPost("/api/process", (ProcessRequest request) => 
    new { processed = true })
   .RequireAuthorization()
   .RequireRateLimiting("subscription-tier");

// Pricing info endpoint
app.MapGet("/api/pricing", () => new
{
    tiers = new[]
    {
        new { name = "Free", limit = 100, price = 0 },
        new { name = "Basic", limit = 1000, price = 29 },
        new { name = "Pro", limit = 10000, price = 99 },
        new { name = "Enterprise", limit = 100000, price = 499 }
    }
});

app.Run();

record ProcessRequest(string Data);
```

---

## Next Steps

### Learn More

- **Previous:** [Chained Strategy](07_Chained_Strategy.md)
- **Next:** [Comparison & Selection Guide](09_Comparison_Selection.md)
- **Compare:** [All Strategies](09_Comparison_Selection.md)

### Implementing Upgrades

```csharp
// Allow users to check their tier
app.MapGet("/api/account/tier", (HttpContext context) =>
{
    var tier = context.User.FindFirst("subscription_tier")?.Value ?? "free";
    var (limit, _) = GetLimitsForTier(tier);
    
    return new
    {
        current_tier = tier,
        daily_limit = limit,
        upgrade_available = tier != "enterprise"
    };
})
.RequireAuthorization();
```

---

## Resources

- **Source Code:** [GitHub - Tiered Example](https://github.com/Fcakiroglu16/SecurityLessons)
- **Pricing Examples:** [Stripe API Pricing](https://stripe.com/pricing)

---

**Part 8 of 10** | [? Chained](07_Chained_Strategy.md) | [Comparison ?](09_Comparison_Selection.md)

---

*Part of the Security Lessons series by Fatih Çak?ro?lu*
