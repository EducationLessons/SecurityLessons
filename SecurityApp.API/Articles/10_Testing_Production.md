# Rate Limiting: Testing & Production Guide

**Series:** Mastering API Rate Limiting in ASP.NET Core 10  
**Part:** 10 of 10  
**Difficulty:** Advanced  
**Reading Time:** 25 minutes

---

## Table of Contents

1. [Introduction](#introduction)
2. [Load Testing with k6](#load-testing-with-k6)
3. [Unit Testing](#unit-testing)
4. [Integration Testing](#integration-testing)
5. [Monitoring & Observability](#monitoring--observability)
6. [Distributed Rate Limiting (Redis)](#distributed-rate-limiting-redis)
7. [Production Best Practices](#production-best-practices)
8. [Troubleshooting](#troubleshooting)

---

## Introduction

Testing and deploying rate limiters correctly is crucial. This final article covers **everything you need** to test, monitor, and run rate limiters in production.

### What You'll Learn

- **Load testing** with k6
- **Unit and integration testing** strategies
- **Monitoring** with Prometheus/Grafana
- **Distributed limiting** with Redis
- **Production deployment** best practices
- **Troubleshooting** common issues

---

## Load Testing with k6

### Installing k6

```bash
# Windows (Chocolatey)
choco install k6

# macOS (Homebrew)
brew install k6

# Linux
sudo gpg -k
sudo gpg --no-default-keyring --keyring /usr/share/keyrings/k6-archive-keyring.gpg --keyserver hkp://keyserver.ubuntu.com:80 --recv-keys C5AD17C747E3415A3642D57D77C6C491D6AC1D69
echo "deb [signed-by=/usr/share/keyrings/k6-archive-keyring.gpg] https://dl.k6.io/deb stable main" | sudo tee /etc/apt/sources.list.d/k6.list
sudo apt-get update
sudo apt-get install k6
```

### Basic Load Test

```javascript
// load-test-basic.js
import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  stages: [
    { duration: '30s', target: 10 },  // Ramp up to 10 users
    { duration: '1m', target: 10 },   // Stay at 10 users
    { duration: '30s', target: 0 },   // Ramp down
  ],
};

export default function () {
  const res = http.get('http://localhost:5292/api/demo/fixed-window');
  
  check(res, {
    'status is 200 or 429': (r) => r.status === 200 || r.status === 429,
    'has rate limit headers': (r) => r.headers['X-RateLimit-Limit'] !== undefined,
  });
  
  if (res.status === 429) {
    console.log(`Rate limited. Retry-After: ${res.headers['Retry-After']}`);
  }
  
  sleep(1);
}

// Run: k6 run load-test-basic.js
```

### Advanced Load Test with Metrics

```javascript
// load-test-advanced.js
import http from 'k6/http';
import { check, sleep } from 'k6';
import { Counter, Rate, Trend } from 'k6/metrics';

// Custom metrics
const successRate = new Rate('successful_requests');
const rateLimitedRate = new Rate('rate_limited_requests');
const retryAfter = new Trend('retry_after_seconds');

export const options = {
  stages: [
    { duration: '1m', target: 50 },   // Ramp up
    { duration: '3m', target: 50 },   // Sustained load
    { duration: '1m', target: 100 },  // Spike
    { duration: '2m', target: 100 },  // Sustained spike
    { duration: '1m', target: 0 },    // Ramp down
  ],
  thresholds: {
    'http_req_duration': ['p(95)<500'],              // 95% under 500ms
    'successful_requests': ['rate>0.9'],             // 90% success
    'rate_limited_requests': ['rate<0.1'],           // Less than 10% limited
  },
};

export default function () {
  const res = http.get('http://localhost:5292/api/demo/sliding-window');
  
  // Track success/failure
  successRate.add(res.status === 200);
  rateLimitedRate.add(res.status === 429);
  
  // Track retry-after header
  if (res.status === 429 && res.headers['Retry-After']) {
    retryAfter.add(parseInt(res.headers['Retry-After']));
  }
  
  check(res, {
    'status is 200': (r) => r.status === 200,
    'status is 429': (r) => r.status === 429,
  });
  
  // Respect Retry-After header
  if (res.status === 429 && res.headers['Retry-After']) {
    const retrySeconds = parseInt(res.headers['Retry-After']);
    console.log(`Respecting Retry-After: ${retrySeconds}s`);
    sleep(retrySeconds);
  } else {
    sleep(1);
  }
}

// Run: k6 run load-test-advanced.js
```

### Testing Different Strategies

```javascript
// load-test-strategies.js
import http from 'k6/http';
import { check, group } from 'k6';

export const options = {
  scenarios: {
    fixed_window: {
      executor: 'constant-vus',
      vus: 20,
      duration: '2m',
      tags: { strategy: 'fixed-window' },
    },
    sliding_window: {
      executor: 'constant-vus',
      vus: 20,
      duration: '2m',
      startTime: '2m',
      tags: { strategy: 'sliding-window' },
    },
    token_bucket: {
      executor: 'ramping-vus',
      startVUs: 0,
      stages: [
        { duration: '30s', target: 50 },
        { duration: '1m', target: 50 },
      ],
      startTime: '4m',
      tags: { strategy: 'token-bucket' },
    },
  },
};

export default function () {
  group('Fixed Window', () => {
    const res = http.get('http://localhost:5292/api/demo/fixed-window');
    check(res, { 'status 200 or 429': (r) => [200, 429].includes(r.status) });
  });
  
  group('Sliding Window', () => {
    const res = http.get('http://localhost:5292/api/demo/sliding-window');
    check(res, { 'status 200 or 429': (r) => [200, 429].includes(r.status) });
  });
  
  group('Token Bucket', () => {
    const res = http.get('http://localhost:5292/api/demo/token-bucket');
    check(res, { 'status 200 or 429': (r) => [200, 429].includes(r.status) });
  });
}

// Run: k6 run load-test-strategies.js
```

---

## Unit Testing

### Testing Rate Limiter Configuration

```csharp
// RateLimiterTests.cs
using Microsoft.AspNetCore.RateLimiting;
using Xunit;

public class RateLimiterConfigurationTests
{
    [Fact]
    public void FixedWindow_Configuration_IsValid()
    {
        // Arrange
        var options = new RateLimiterOptions();
        
        // Act
        FixedWindowRateLimiter.Configure(options);
        
        // Assert
        Assert.NotNull(options);
        // Additional assertions on configuration
    }
    
    [Theory]
    [InlineData("free", 10)]
    [InlineData("basic", 50)]
    [InlineData("pro", 200)]
    [InlineData("enterprise", 1000)]
    public void TieredLimiter_ReturnsCorrectLimits(string tier, int expectedLimit)
    {
        // Arrange & Act
        var (limit, _) = TieredRateLimiter.GetLimitsForTier(
            Enum.Parse<TieredRateLimiter.Tier>(tier, true));
        
        // Assert
        Assert.Equal(expectedLimit, limit);
    }
}
```

### Testing Rate Limiter Behavior

```csharp
// RateLimiterBehaviorTests.cs
using System.Threading.RateLimiting;
using Xunit;

public class RateLimiterBehaviorTests
{
    [Fact]
    public async Task FixedWindow_AllowsUpToLimit()
    {
        // Arrange
        var limiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1)
        });
        
        // Act: Try to acquire 10 permits
        var results = new List<bool>();
        for (int i = 0; i < 10; i++)
        {
            using var lease = await limiter.AcquireAsync();
            results.Add(lease.IsAcquired);
        }
        
        // Try 11th request
        using var lease11 = await limiter.AcquireAsync();
        
        // Assert
        Assert.All(results, result => Assert.True(result));
        Assert.False(lease11.IsAcquired);
    }
    
    [Fact]
    public async Task TokenBucket_AllowsBurst()
    {
        // Arrange
        var limiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
        {
            TokenLimit = 20,
            TokensPerPeriod = 5,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1),
            AutoReplenishment = true
        });
        
        // Act: Burst 20 requests
        var burstResults = new List<bool>();
        for (int i = 0; i < 20; i++)
        {
            using var lease = await limiter.AcquireAsync();
            burstResults.Add(lease.IsAcquired);
        }
        
        // Try 21st (should fail)
        using var lease21 = await limiter.AcquireAsync();
        
        // Wait for refill
        await Task.Delay(TimeSpan.FromSeconds(1));
        
        // Try after refill (should succeed)
        using var leaseAfterRefill = await limiter.AcquireAsync();
        
        // Assert
        Assert.All(burstResults, result => Assert.True(result));
        Assert.False(lease21.IsAcquired);
        Assert.True(leaseAfterRefill.IsAcquired);
    }
}
```

---

## Integration Testing

### Full API Integration Tests

```csharp
// RateLimiterIntegrationTests.cs
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class RateLimiterIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public RateLimiterIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FixedWindow_RejectsAfterLimit()
    {
        // Arrange
        const int limit = 10;
        
        // Act: Send requests up to limit
        var successCount = 0;
        for (int i = 0; i < limit; i++)
        {
            var response = await _client.GetAsync("/api/demo/fixed-window");
            if (response.IsSuccessStatusCode)
                successCount++;
        }
        
        // Try one more (should be rejected)
        var rejectedResponse = await _client.GetAsync("/api/demo/fixed-window");
        
        // Assert
        Assert.Equal(limit, successCount);
        Assert.Equal(HttpStatusCode.TooManyRequests, rejectedResponse.StatusCode);
        Assert.True(rejectedResponse.Headers.Contains("Retry-After"));
    }

    [Fact]
    public async Task PerUser_IndependentLimits()
    {
        // Arrange
        var client1 = _factory.CreateClient();
        var client2 = _factory.CreateClient();
        
        // Act: User 1 exhausts their limit
        for (int i = 0; i < 30; i++)
        {
            await client1.GetAsync("/api/demo/per-user");
        }
        
        // Try one more for user 1
        var user1Rejected = await client1.GetAsync("/api/demo/per-user");
        
        // User 2 should still work
        var user2Success = await client2.GetAsync("/api/demo/per-user");
        
        // Assert
        Assert.Equal(HttpStatusCode.TooManyRequests, user1Rejected.StatusCode);
        Assert.Equal(HttpStatusCode.OK, user2Success.StatusCode);
    }

    [Fact]
    public async Task ChainedLimiter_AllLayersEnforced()
    {
        // Arrange
        const int concurrencyLimit = 3;
        const int userLimit = 10;
        
        // Act: Test concurrency layer
        var concurrentTasks = Enumerable.Range(0, 10)
            .Select(_ => _client.GetAsync("/api/demo/chained"))
            .ToList();
        
        var responses = await Task.WhenAll(concurrentTasks);
        
        // Assert: Some should be queued/rejected due to concurrency
        var rejected = responses.Count(r => r.StatusCode == HttpStatusCode.TooManyRequests);
        Assert.True(rejected > 0, "Concurrency limit should reject some requests");
    }
}
```

### Testing with Different Users

```csharp
// MultiUserIntegrationTests.cs
public class MultiUserIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task TieredLimiter_DifferentLimitsPerTier()
    {
        // Arrange
        var factory = new WebApplicationFactory<Program>();
        var freeClient = factory.CreateClient();
        var proClient = factory.CreateClient();
        
        // Act: Free tier (10 requests/min)
        var freeCount = 0;
        for (int i = 0; i < 15; i++)
        {
            var response = await freeClient.GetAsync("/api/demo/tiered?tier=free");
            if (response.IsSuccessStatusCode)
                freeCount++;
        }
        
        // Pro tier (200 requests/min)
        var proCount = 0;
        for (int i = 0; i < 15; i++)
        {
            var response = await proClient.GetAsync("/api/demo/tiered?tier=pro");
            if (response.IsSuccessStatusCode)
                proCount++;
        }
        
        // Assert
        Assert.True(freeCount <= 10, "Free tier should be limited to 10");
        Assert.Equal(15, proCount);  // Pro tier should handle all 15
    }
}
```

---

## Monitoring & Observability

### Prometheus Metrics

```csharp
// RateLimitMetrics.cs
using Prometheus;

public class RateLimitMetrics
{
    private static readonly Counter RequestsTotal = Metrics
        .CreateCounter(
            "ratelimit_requests_total",
            "Total number of requests",
            new CounterConfiguration
            {
                LabelNames = new[] { "policy", "endpoint", "result" }
            });
    
    private static readonly Counter RequestsRejected = Metrics
        .CreateCounter(
            "ratelimit_requests_rejected_total",
            "Total number of rejected requests",
            new CounterConfiguration
            {
                LabelNames = new[] { "policy", "endpoint", "reason" }
            });
    
    private static readonly Histogram WaitTime = Metrics
        .CreateHistogram(
            "ratelimit_wait_seconds",
            "Time spent waiting in queue",
            new HistogramConfiguration
            {
                LabelNames = new[] { "policy" },
                Buckets = Histogram.ExponentialBuckets(0.001, 2, 10)
            });
    
    private static readonly Gauge ActiveRequests = Metrics
        .CreateGauge(
            "ratelimit_active_requests",
            "Number of currently active requests",
            new GaugeConfiguration
            {
                LabelNames = new[] { "policy" }
            });
    
    public static void RecordRequest(string policy, string endpoint, bool allowed)
    {
        RequestsTotal
            .WithLabels(policy, endpoint, allowed ? "allowed" : "rejected")
            .Inc();
    }
    
    public static void RecordRejection(string policy, string endpoint, string reason)
    {
        RequestsRejected
            .WithLabels(policy, endpoint, reason)
            .Inc();
    }
    
    public static void RecordWaitTime(string policy, double seconds)
    {
        WaitTime
            .WithLabels(policy)
            .Observe(seconds);
    }
    
    public static IDisposable TrackActiveRequest(string policy)
    {
        ActiveRequests.WithLabels(policy).Inc();
        return new ActiveRequestTracker(policy);
    }
    
    private class ActiveRequestTracker : IDisposable
    {
        private readonly string _policy;
        
        public ActiveRequestTracker(string policy)
        {
            _policy = policy;
        }
        
        public void Dispose()
        {
            ActiveRequests.WithLabels(_policy).Dec();
        }
    }
}
```

### Integration with Rate Limiter

```csharp
// Program.cs with metrics
builder.Services.AddRateLimiter(options =>
{
    options.AddSlidingWindowLimiter("api", opt =>
    {
        opt.PermitLimit = 100;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.SegmentsPerWindow = 6;
    });
    
    options.OnRejected = async (context, ct) =>
    {
        var policy = "api"; // Extract from context
        var endpoint = context.HttpContext.Request.Path.Value ?? "/";
        
        // Record rejection
        RateLimitMetrics.RecordRequest(policy, endpoint, allowed: false);
        RateLimitMetrics.RecordRejection(policy, endpoint, "limit_exceeded");
        
        // Log
        var logger = context.HttpContext.RequestServices
            .GetRequiredService<ILogger<Program>>();
        logger.LogWarning(
            "Rate limit exceeded: Policy={Policy}, Endpoint={Endpoint}",
            policy, endpoint);
        
        // Response
        context.HttpContext.Response.StatusCode = 429;
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            error = "rate_limit_exceeded",
            message = "Too many requests"
        }, ct);
    };
});

// Middleware to track active requests
app.Use(async (context, next) =>
{
    using var _ = RateLimitMetrics.TrackActiveRequest("api");
    await next();
});

// Expose Prometheus endpoint
app.MapMetrics();
```

### Grafana Dashboard Queries

```promql
# Request rate by policy
rate(ratelimit_requests_total[5m])

# Rejection rate
rate(ratelimit_requests_rejected_total[5m]) 
  / rate(ratelimit_requests_total[5m])

# P95 wait time
histogram_quantile(0.95, 
  rate(ratelimit_wait_seconds_bucket[5m]))

# Active requests
ratelimit_active_requests

# Top rejected endpoints
topk(10, 
  sum by (endpoint) (
    rate(ratelimit_requests_rejected_total[5m])
  ))

# Rejection reasons
sum by (reason) (
  rate(ratelimit_requests_rejected_total[5m]))
```

---

## Distributed Rate Limiting (Redis)

### Why Distributed?

```
Problem: Multiple API Instances

Instance 1: 50 requests/min
Instance 2: 50 requests/min
Instance 3: 50 requests/min

Total: 150 requests/min (3x intended limit!)

Solution: Shared state in Redis
All instances ? Redis ? True limit enforced
```

### Redis Implementation

```csharp
// RedisRateLimiter.cs
using StackExchange.Redis;

public class RedisRateLimiter
{
    private readonly IConnectionMultiplexer _redis;
    
    public RedisRateLimiter(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }
    
    /// <summary>
    /// Sliding window algorithm in Redis
    /// </summary>
    public async Task<bool> AllowRequestAsync(
        string key, 
        int limit, 
        TimeSpan window)
    {
        var db = _redis.GetDatabase();
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var windowStart = now - (long)window.TotalSeconds;
        
        // Lua script for atomic operation
        var script = @"
            local key = KEYS[1]
            local now = tonumber(ARGV[1])
            local window_start = tonumber(ARGV[2])
            local limit = tonumber(ARGV[3])
            
            -- Remove old entries
            redis.call('ZREMRANGEBYSCORE', key, 0, window_start)
            
            -- Count current window
            local current = redis.call('ZCARD', key)
            
            if current < limit then
                -- Add current request
                redis.call('ZADD', key, now, now)
                redis.call('EXPIRE', key, ARGV[4])
                return 1
            else
                return 0
            end
        ";
        
        var result = await db.ScriptEvaluateAsync(
            script,
            new RedisKey[] { key },
            new RedisValue[] 
            { 
                now, 
                windowStart, 
                limit, 
                (long)window.TotalSeconds 
            });
        
        return (int)result == 1;
    }
    
    /// <summary>
    /// Token bucket algorithm in Redis
    /// </summary>
    public async Task<bool> AllowTokenBucketAsync(
        string key,
        int capacity,
        int refillRate,
        TimeSpan refillPeriod)
    {
        var db = _redis.GetDatabase();
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        
        var script = @"
            local key = KEYS[1]
            local capacity = tonumber(ARGV[1])
            local refill_rate = tonumber(ARGV[2])
            local refill_period_ms = tonumber(ARGV[3])
            local now = tonumber(ARGV[4])
            
            -- Get current state
            local tokens = tonumber(redis.call('HGET', key, 'tokens') or capacity)
            local last_refill = tonumber(redis.call('HGET', key, 'last_refill') or now)
            
            -- Calculate refill
            local elapsed = now - last_refill
            local refill_count = math.floor(elapsed / refill_period_ms) * refill_rate
            tokens = math.min(capacity, tokens + refill_count)
            
            -- Check if request allowed
            if tokens >= 1 then
                tokens = tokens - 1
                redis.call('HSET', key, 'tokens', tokens)
                redis.call('HSET', key, 'last_refill', now)
                redis.call('EXPIRE', key, 3600)
                return 1
            else
                return 0
            end
        ";
        
        var result = await db.ScriptEvaluateAsync(
            script,
            new RedisKey[] { key },
            new RedisValue[] 
            { 
                capacity, 
                refillRate, 
                (long)refillPeriod.TotalMilliseconds,
                now 
            });
        
        return (int)result == 1;
    }
}
```

### Integration with ASP.NET Core

```csharp
// Program.cs with Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")));

builder.Services.AddSingleton<RedisRateLimiter>();

// Custom rate limiting middleware
app.Use(async (context, next) =>
{
    var redisLimiter = context.RequestServices.GetRequiredService<RedisRateLimiter>();
    var userId = context.User.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "anonymous";
    var key = $"ratelimit:{userId}";
    
    var allowed = await redisLimiter.AllowRequestAsync(
        key, 
        limit: 100, 
        window: TimeSpan.FromMinutes(1));
    
    if (!allowed)
    {
        context.Response.StatusCode = 429;
        await context.Response.WriteAsJsonAsync(new
        {
            error = "rate_limit_exceeded",
            message = "Too many requests"
        });
        return;
    }
    
    await next();
});
```

---

## Production Best Practices

### 1. Graceful Degradation

```csharp
// Fallback when rate limiter fails
builder.Services.AddRateLimiter(options =>
{
    options.AddSlidingWindowLimiter("api", opt =>
    {
        opt.PermitLimit = 100;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.SegmentsPerWindow = 6;
    });
    
    options.OnRejected = async (context, ct) =>
    {
        try
        {
            // Normal rejection handling
            context.HttpContext.Response.StatusCode = 429;
            await context.HttpContext.Response.WriteAsJsonAsync(new
            {
                error = "rate_limit_exceeded"
            }, ct);
        }
        catch (Exception ex)
        {
            // Log but don't crash
            var logger = context.HttpContext.RequestServices
                .GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Error in rate limit rejection handler");
        }
    };
});
```

### 2. Health Checks

```csharp
// RateLimiterHealthCheck.cs
using Microsoft.Extensions.Diagnostics.HealthChecks;

public class RateLimiterHealthCheck : IHealthCheck
{
    private readonly IConnectionMultiplexer _redis;
    
    public RateLimiterHealthCheck(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }
    
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var db = _redis.GetDatabase();
            await db.PingAsync();
            
            return HealthCheckResult.Healthy("Redis rate limiter is healthy");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Redis rate limiter is unhealthy",
                exception: ex);
        }
    }
}

// Register
builder.Services.AddHealthChecks()
    .AddCheck<RateLimiterHealthCheck>("rate-limiter");

app.MapHealthChecks("/health");
```

### 3. Configuration Management

```json
// appsettings.Production.json
{
  "RateLimiting": {
    "Enabled": true,
    "Policies": {
      "Api": {
        "Strategy": "SlidingWindow",
        "PermitLimit": 100,
        "WindowMinutes": 1,
        "SegmentsPerWindow": 6,
        "QueueLimit": 10
      },
      "Auth": {
        "Strategy": "FixedWindow",
        "PermitLimit": 5,
        "WindowMinutes": 1,
        "QueueLimit": 0
      }
    },
    "Redis": {
      "Enabled": true,
      "ConnectionString": "localhost:6379"
    }
  }
}
```

### 4. Logging Strategy

```csharp
// Structured logging
options.OnRejected = async (context, ct) =>
{
    var logger = context.HttpContext.RequestServices
        .GetRequiredService<ILogger<Program>>();
    
    logger.LogWarning(
        "Rate limit exceeded: " +
        "User={User}, " +
        "IP={IP}, " +
        "Path={Path}, " +
        "Policy={Policy}, " +
        "Limit={Limit}",
        context.HttpContext.User.Identity?.Name ?? "Anonymous",
        context.HttpContext.Connection.RemoteIpAddress,
        context.HttpContext.Request.Path,
        "api",
        100);
    
    // Don't log sensitive data!
    // Don't log request bodies
    // Use structured logging
    
    context.HttpContext.Response.StatusCode = 429;
    await context.HttpContext.Response.WriteAsJsonAsync(new
    {
        error = "rate_limit_exceeded"
    }, ct);
};
```

---

## Troubleshooting

### Common Issues

#### Issue 1: Rate Limits Not Working

```csharp
// Problem: Forgot to call UseRateLimiter()
var app = builder.Build();
// app.UseRateLimiter(); // Missing!

// Solution: Add middleware
app.UseRateLimiter();  // Must be before endpoints
app.MapGet("/api/data", GetData);
```

#### Issue 2: Per-User Not Partitioning

```csharp
// Problem: All users share same bucket
options.AddPolicy("per-user", context =>
{
    // Wrong: Same key for everyone
    return RateLimitPartition.GetFixedWindowLimiter(
        "shared-key",  // ? Same for all users!
        _ => new FixedWindowRateLimiterOptions { ... });
});

// Solution: Unique key per user
options.AddPolicy("per-user", context =>
{
    var userId = GetUserId(context);
    return RateLimitPartition.GetFixedWindowLimiter(
        userId,  // ? Unique per user
        _ => new FixedWindowRateLimiterOptions { ... });
});
```

#### Issue 3: Distributed Limiting Not Synced

```csharp
// Problem: Each instance has separate state
// Solution: Use Redis (see Distributed section)

// Verify Redis is working
var redis = services.GetRequiredService<IConnectionMultiplexer>();
var db = redis.GetDatabase();
await db.StringSetAsync("test", "value");
var value = await db.StringGetAsync("test");
Debug.Assert(value == "value", "Redis not working!");
```

#### Issue 4: Memory Leak with Per-User

```csharp
// Problem: Unlimited partition creation
// Millions of users = Gigabytes of memory

// Solution: Limit partitions or use Redis
options.AddPolicy("per-user-safe", context =>
{
    var userId = GetUserId(context);
    
    // Option 1: Bucket users into groups
    var bucket = Math.Abs(userId.GetHashCode()) % 1000;
    var partitionKey = $"bucket-{bucket}";
    
    // Option 2: Use Redis (recommended for scale)
    return RateLimitPartition.GetFixedWindowLimiter(
        partitionKey,
        _ => new FixedWindowRateLimiterOptions { ... });
});
```

---

## Series Complete!

### What You've Learned

? **7 Rate Limiting Strategies** - From basic to advanced  
? **Complete Implementations** - Production-ready code  
? **Load Testing** - k6 scripts and scenarios  
? **Testing** - Unit and integration tests  
? **Monitoring** - Prometheus and Grafana  
? **Distributed** - Redis-based limiting  
? **Production** - Best practices and troubleshooting

### Next Actions

1. **Choose your strategy** - Review [Comparison Guide](09_Comparison_Selection.md)
2. **Implement** - Use code from relevant articles
3. **Test** - Load test with k6
4. **Monitor** - Set up Prometheus metrics
5. **Deploy** - Follow production best practices

### Resources

- **Source Code:** [GitHub - All Examples](https://github.com/Fcakiroglu16/SecurityLessons)
- **k6 Documentation:** [k6.io/docs](https://k6.io/docs/)
- **Prometheus:** [prometheus.io](https://prometheus.io/)
- **Redis:** [redis.io](https://redis.io/)

---

## Article Series

1. [Overview](01_RateLimiting_Overview.md)
2. [Fixed Window Strategy](02_Fixed_Window_Strategy.md)
3. [Sliding Window Strategy](03_Sliding_Window_Strategy.md)
4. [Token Bucket Strategy](04_Token_Bucket_Strategy.md)
5. [Concurrency Strategy](05_Concurrency_Strategy.md)
6. [Per-User Strategy](06_Per_User_Strategy.md)
7. [Chained Strategy](07_Chained_Strategy.md)
8. [Tiered Strategy](08_Tiered_Strategy.md)
9. [Comparison & Selection Guide](09_Comparison_Selection.md)
10. ? **Testing & Production Guide** (This article)

---

**Part 10 of 10** | [? Comparison](09_Comparison_Selection.md) | **Series Complete!** ??

---

*Part of the Security Lessons series by Fatih Çak?ro?lu*

---

## Thank You!

Thank you for reading this comprehensive 10-part series on API Rate Limiting in ASP.NET Core 10. I hope these articles help you build robust, scalable, and secure APIs.

**Questions or feedback?** Open an issue on GitHub or contribute to the project!

**Star the repo** if you found it useful: ? [SecurityLessons](https://github.com/Fcakiroglu16/SecurityLessons)

---

**Happy Coding!** ??
