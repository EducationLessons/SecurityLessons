# Rate Limiting in ASP.NET Core 10

A comprehensive demonstration of different rate limiting strategies using ASP.NET Core's built-in rate limiting middleware.

## ?? Table of Contents

- [Overview](#overview)
- [Rate Limiting Strategies](#rate-limiting-strategies)
- [Quick Start](#quick-start)
- [Testing Guide](#testing-guide)
- [Use Case Recommendations](#use-case-recommendations)
- [Best Practices](#best-practices)

---

## Overview

This project demonstrates **7 different rate limiting strategies**, each implemented in its own class with dedicated endpoints for testing.

### Why Rate Limiting?

- ??? **Protect Resources**: Prevent server overload
- ?? **Monetization**: Implement tiered pricing models
- ?? **Fair Usage**: Ensure equal access for all users
- ?? **Security**: Mitigate DDoS and brute-force attacks
- ?? **Cost Control**: Manage infrastructure costs

---

## Rate Limiting Strategies

### 1. Fixed Window (`FixedWindowRateLimiter.cs`)

**Endpoint**: `GET /api/demo/fixed-window`

**Configuration**:
- **Limit**: 10 requests per minute
- **Window**: Fixed 60-second intervals
- **Queue**: 2 requests

**How it works**:
```
Time Window: [10:00:00 - 10:00:59]
Requests: 1, 2, 3, ... 10 ? (allowed)
Request 11: ? (rejected)

Time Window: [10:01:00 - 10:01:59]
Counter resets to 0
Requests: 1, 2, 3, ... 10 ? (allowed again)
```

**Pros**:
- ? Simple to understand
- ? Low memory usage
- ? Predictable behavior

**Cons**:
- ? Traffic bursts at window boundaries
- ? 10 requests at 10:00:59, 10 more at 10:01:00 = 20 in 2 seconds

**Best for**:
- Simple APIs with consistent traffic
- Basic quota enforcement
- Internal APIs

---

### 2. Sliding Window (`SlidingWindowRateLimiter.cs`)

**Endpoint**: `GET /api/demo/sliding-window`

**Configuration**:
- **Limit**: 15 requests per minute
- **Segments**: 6 segments (10 seconds each)
- **Queue**: 3 requests

**How it works**:
```
Window divided into 6 segments of 10 seconds each

Segment: [0-10][10-20][20-30][30-40][40-50][50-60]
Requests:  2     3      2      3      2      3   = 15 total

At 35 seconds:
- Old segments (0-10, 10-20) expire
- You have capacity for requests in current window
```

**Calculation**:
```
Available = Limit - (PreviousSegmentCount × OverlapPercentage + CurrentCount)
```

**Pros**:
- ? Smoother than Fixed Window
- ? Prevents boundary bursts
- ? Better traffic distribution

**Cons**:
- ? Slightly more complex
- ? Higher memory usage (tracks segments)

**Best for**:
- Production APIs
- Public-facing services
- When smooth traffic is important

---

### 3. Token Bucket (`TokenBucketRateLimiter.cs`)

**Endpoint**: `GET /api/demo/token-bucket`

**Configuration**:
- **Token Limit**: 20 tokens (bucket capacity)
- **Refill Rate**: 5 tokens per 10 seconds
- **Queue**: 5 requests

**How it works**:
```
Start: ?? [20 tokens]

Burst 20 requests:
?? [0 tokens] - All used

After 10 seconds:
?? [5 tokens] - Refilled

After 20 seconds:
?? [10 tokens] - More refilled

After 40 seconds:
?? [20 tokens] - Back to full
```

**Formula**:
```
Available Tokens = Min(TokenLimit, CurrentTokens + (ElapsedTime / RefillPeriod × TokensPerPeriod))
```

**Pros**:
- ? Allows controlled bursts
- ? Flexible refill rate
- ? Good for variable traffic

**Cons**:
- ? More complex to configure
- ? Harder to predict limits

**Best for**:
- APIs with bursty traffic
- File upload/download
- Image processing
- Batch operations

---

### 4. Concurrency (`ConcurrencyRateLimiter.cs`)

**Endpoint**: `GET /api/demo/concurrency`

**Configuration**:
- **Concurrent Limit**: 5 simultaneous requests
- **Queue**: 10 requests
- **Delay**: 2 seconds per request (simulated work)

**How it works**:
```
Request 1-5: ?? Processing
Request 6-15: ?? Queued
Request 16+: ?? Rejected (429)

When Request 1 completes:
Request 6: ?? Starts processing
```

**Key Difference**: Limits **simultaneous** requests, not rate.

**Pros**:
- ? Protects resources
- ? Prevents resource exhaustion
- ? Good for long operations

**Cons**:
- ? Doesn't limit request rate
- ? All requests could come at once

**Best for**:
- Database-heavy operations
- File uploads/downloads
- Long-running processes
- Resource-intensive tasks

---

### 5. Per-User Partitioned (`PerUserRateLimiter.cs`)

**Endpoint**: `GET /api/demo/per-user`

**Configuration**:
- **Limit**: 30 requests per minute per IP
- **Partition Key**: IP Address
- **Queue**: 5 requests per user

**How it works**:
```
User A (IP: 192.168.1.1):
?? 30 requests/min

User B (IP: 192.168.1.2):
?? 30 requests/min

Users don't affect each other's limits!
```

**Pros**:
- ? Fair resource allocation
- ? Independent limits per user
- ? Prevents one user from blocking others

**Cons**:
- ? Higher memory usage (per-user state)
- ? IP-based tracking can be bypassed

**Best for**:
- Multi-tenant applications
- Public APIs
- SaaS products
- Fair usage enforcement

---

### 6. Chained (`ChainedRateLimiter.cs`)

**Endpoint**: `GET /api/demo/chained`

**Configuration**:
- **Concurrency**: 3 simultaneous requests
- **Queue**: 2 requests
- **Delay**: 1 second per request

**How it works**:
```
Request must pass ALL checks:
1. ? Concurrency slot available? (?3 concurrent)
2. ? Other limiters pass?

Both must be true to proceed.
```

**Pros**:
- ? Comprehensive protection
- ? Multiple constraints
- ? Fine-grained control

**Cons**:
- ? Complex configuration
- ? Harder to debug
- ? May be overly restrictive

**Best for**:
- Critical resources
- Payment processing
- High-security endpoints
- Admin operations

---

### 7. Tiered (`TieredRateLimiter.cs`)

**Endpoint**: `GET /api/demo/tiered?tier=gold`

**Configuration**:
| Tier | Limit | Queue | Use Case |
|------|-------|-------|----------|
| Bronze | 10/min | 2 | Free tier |
| Silver | 50/min | 5 | Basic plan |
| Gold | 200/min | 10 | Pro plan |
| Platinum | 1000/min | 20 | Enterprise |

**How it works**:
```
User sends: GET /api/demo/tiered?tier=gold

Server:
1. Reads tier from query param or header
2. Looks up limit for that tier
3. Applies appropriate rate limit
```

**Tier Detection**:
```csharp
Query: ?tier=gold
Header: X-User-Tier: gold
Default: bronze
```

**Pros**:
- ? Monetization-ready
- ? Fair pricing tiers
- ? Easy to upgrade users

**Cons**:
- ? Requires tier management
- ? Need authentication system

**Best for**:
- SaaS applications
- Freemium models
- API monetization
- Partner integrations

---

## Quick Start

### 1. Run the Application

```bash
dotnet run --project SecurityApp.API
```

Application starts at: `http://localhost:5292`

### 2. View Documentation

```http
GET http://localhost:5292/api/rate-limit/info
```

### 3. Test a Strategy

```http
GET http://localhost:5292/api/demo/fixed-window
```

---

## Testing Guide

### Using .http File

Open `RateLimiting.http` in Visual Studio and click "Send Request" on each test.

### Using PowerShell

```powershell
# Test Fixed Window
for ($i = 1; $i -le 15; $i++) {
    Write-Host "Request $i"
    Invoke-RestMethod -Uri "http://localhost:5292/api/demo/fixed-window"
}
```

### Using curl

```bash
# Test Fixed Window
for i in {1..15}; do
    echo "Request $i"
    curl http://localhost:5292/api/demo/fixed-window
done
```

### Test Scenarios

#### Scenario 1: Fixed Window Boundary Burst
```
1. Make 10 requests at 59 seconds of a minute (all succeed)
2. Wait 2 seconds (new window starts)
3. Make 10 more requests (all succeed)
4. Result: 20 requests in 3 seconds! ??
```

#### Scenario 2: Token Bucket Burst Test
```
1. Make 20 rapid requests (all succeed - uses all tokens)
2. Make 10 more requests (all rejected - no tokens)
3. Wait 10 seconds (get 5 tokens back)
4. Make 5 requests (all succeed)
```

#### Scenario 3: Concurrency Test
```
1. Open multiple terminals/browsers
2. Send 10 simultaneous requests to /api/demo/concurrency
3. First 5 process immediately
4. Next 5 queue or reject
```

#### Scenario 4: Tier Comparison
```
Bronze:   GET /api/demo/tiered?tier=bronze   (10/min)
Silver:   GET /api/demo/tiered?tier=silver   (50/min)
Gold:     GET /api/demo/tiered?tier=gold     (200/min)
Platinum: GET /api/demo/tiered?tier=platinum (1000/min)
```

---

## Use Case Recommendations

### Public REST API
? **Recommended**: Sliding Window + Per-User

**Why**: Smooth traffic distribution and fair per-user limits.

```csharp
app.MapGet("/api/users", ...)
   .RequireRateLimiting("SlidingWindow");
```

### File Upload API
? **Recommended**: Token Bucket + Concurrency

**Why**: Allows bursts but limits concurrent uploads.

```csharp
app.MapPost("/api/upload", ...)
   .RequireRateLimiting("TokenBucket");
```

### Admin Dashboard
? **Recommended**: Fixed Window

**Why**: Simple, internal use, consistent traffic.

```csharp
app.MapGet("/admin/stats", ...)
   .RequireRateLimiting("FixedWindow");
```

### SaaS Product API
? **Recommended**: Tiered

**Why**: Different limits for different pricing plans.

```csharp
app.MapGet("/api/data", ...)
   .RequireRateLimiting("Tiered");
```

### Payment Processing
? **Recommended**: Chained (Concurrency + Fixed Window)

**Why**: Multiple protection layers for critical operations.

```csharp
app.MapPost("/api/payment", ...)
   .RequireRateLimiting("Chained");
```

### Long-Running Reports
? **Recommended**: Concurrency

**Why**: Limits simultaneous processing, not rate.

```csharp
app.MapPost("/api/report/generate", ...)
   .RequireRateLimiting("Concurrency");
```

---

## Best Practices

### 1. Choose the Right Strategy

? **Don't use Fixed Window** if boundary bursts are a problem  
? **Use Sliding Window** for smoother limits

? **Don't use Concurrency** if you need rate limiting  
? **Use Fixed/Sliding Window** for rate limiting

### 2. Set Appropriate Limits

```csharp
// Too restrictive (users will complain)
options.PermitLimit = 5;
options.Window = TimeSpan.FromMinutes(1);

// Too permissive (server can be overwhelmed)
options.PermitLimit = 10000;
options.Window = TimeSpan.FromSeconds(1);

// Good balance
options.PermitLimit = 100;
options.Window = TimeSpan.FromMinutes(1);
```

### 3. Use Queuing Wisely

```csharp
// No queue (reject immediately)
options.QueueLimit = 0;

// Small queue (for minor bursts)
options.QueueLimit = 5;

// Large queue (may delay responses too much)
options.QueueLimit = 100; // ? Not recommended
```

### 4. Return Helpful Error Messages

```csharp
options.OnRejected = async (context, ct) =>
{
    context.HttpContext.Response.StatusCode = 429;
    
    // Include Retry-After header
    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
    {
        context.HttpContext.Response.Headers.RetryAfter = 
            retryAfter.TotalSeconds.ToString();
    }

    await context.HttpContext.Response.WriteAsJsonAsync(new
    {
        Error = "Too Many Requests",
        Message = "Rate limit exceeded. Please try again later.",
        RetryAfter = retryAfter?.TotalSeconds ?? 60
    }, ct);
};
```

### 5. Monitor Rate Limit Rejections

```csharp
options.OnRejected = async (context, ct) =>
{
    // Log rejections for monitoring
    var logger = context.HttpContext.RequestServices
        .GetRequiredService<ILogger<Program>>();
    
    logger.LogWarning("Rate limit exceeded for {IP} on {Endpoint}",
        context.HttpContext.Connection.RemoteIpAddress,
        context.HttpContext.Request.Path);
    
    // Track metrics
    // metrics.IncrementRateLimitRejection();
    
    // ... send response
};
```

### 6. Test Under Load

```bash
# Apache Bench
ab -n 1000 -c 10 http://localhost:5292/api/demo/fixed-window

# k6 Load Testing
k6 run loadtest.js
```

### 7. Document Your Limits

Include in API documentation:
- Rate limit per endpoint
- Time window
- Response codes (429)
- Retry-After header
- How to increase limits

---

## Response Codes

| Code | Meaning | When |
|------|---------|------|
| **200 OK** | Success | Request within limit |
| **429 Too Many Requests** | Rate limited | Exceeded limit |
| **503 Service Unavailable** | Overloaded | Server at capacity |

### 429 Response Example

```json
{
  "error": "Too Many Requests",
  "message": "Rate limit exceeded. Please try again later.",
  "retryAfter": 45
}
```

**Headers**:
```
HTTP/1.1 429 Too Many Requests
Retry-After: 45
```

---

## Comparison Matrix

| Strategy | Complexity | Memory | Bursts | Smoothness | Use Case |
|----------|-----------|---------|---------|------------|----------|
| Fixed Window | Low | Low | ? Allows | Low | Simple APIs |
| Sliding Window | Medium | Medium | ?? Reduces | High | Production APIs |
| Token Bucket | High | Medium | ? Controls | Medium | Bursty traffic |
| Concurrency | Low | Low | N/A | N/A | Long operations |
| Per-User | Medium | High | Varies | Varies | Multi-tenant |
| Chained | High | High | ? Strict | High | Critical resources |
| Tiered | Medium | Medium | Varies | Varies | SaaS products |

---

## Further Reading

- [ASP.NET Core Rate Limiting](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)
- [System.Threading.RateLimiting](https://learn.microsoft.com/en-us/dotnet/api/system.threading.ratelimiting)
- [RFC 6585 - HTTP 429 Status Code](https://datatracker.ietf.org/doc/html/rfc6585#section-4)

---

## License

MIT License

---

## Author

Security Lessons Project  
GitHub: [@Fcakiroglu16](https://github.com/Fcakiroglu16)
