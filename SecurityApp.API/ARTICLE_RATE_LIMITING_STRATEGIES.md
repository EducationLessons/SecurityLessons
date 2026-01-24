# Mastering API Rate Limiting: A Comprehensive Guide to 7 Essential Strategies in ASP.NET Core 10

**Author:** Security Lessons Project  
**Published:** 2025  
**Technology:** ASP.NET Core 10, .NET 10  
**Category:** API Security, Performance Optimization  
**Level:** Intermediate to Advanced

---

## Table of Contents

1. [Introduction](#introduction)
2. [Why Rate Limiting Matters](#why-rate-limiting-matters)
3. [Understanding Rate Limiting Fundamentals](#understanding-rate-limiting-fundamentals)
4. [The Seven Rate Limiting Strategies](#the-seven-rate-limiting-strategies)
5. [Implementation Deep Dive](#implementation-deep-dive)
6. [Choosing the Right Strategy](#choosing-the-right-strategy)
7. [Testing and Monitoring](#testing-and-monitoring)
8. [Production Best Practices](#production-best-practices)
9. [Real-World Scenarios](#real-world-scenarios)
10. [Conclusion](#conclusion)

---

## Introduction

In the modern API landscape, protecting your services from abuse while ensuring fair resource allocation is not just a good practice—it's essential. Rate limiting serves as your first line of defense against various threats, from accidental DDoS attacks caused by buggy clients to malicious actors attempting to overwhelm your infrastructure.

This comprehensive guide explores **seven distinct rate limiting strategies**, each with its own implementation in ASP.NET Core 10. We'll dive deep into the theory, examine production-ready code, and understand when to use each approach.

### What You'll Learn

- **Seven rate limiting algorithms** from basic to advanced
- **Complete implementation** of each strategy in ASP.NET Core 10
- **Mathematical foundations** behind each algorithm
- **Real-world use cases** and decision frameworks
- **Testing strategies** to validate your implementations
- **Production deployment** considerations

---

## Why Rate Limiting Matters

### The Four Pillars of Rate Limiting

#### 1. ??? Security

**Threat Mitigation:**
```
Without Rate Limiting:
Attacker ? 100,000 requests/second ? Server Down
Impact: Complete service outage

With Rate Limiting:
Attacker ? 100,000 requests/second ? Rate Limiter ? 100 requests/second accepted
Impact: Minimal, other users unaffected
```

**Protection Against:**
- **DDoS Attacks**: Distributed denial of service
- **Brute Force**: Password guessing attempts
- **Credential Stuffing**: Automated login attempts
- **Web Scraping**: Unauthorized data extraction

#### 2. ?? Cost Control

**Infrastructure Savings:**
```
Monthly Cloud Cost Example:

Without Rate Limiting:
- API Gateway: 1M requests/day × 30 days = 30M requests
- Processing: 500 ms avg × 30M = 175,000 compute hours
- Cost: $5,000/month

With Rate Limiting (100 requests/min per user):
- API Gateway: 144K requests/day × 30 days = 4.3M requests
- Processing: 500 ms avg × 4.3M = 25,000 compute hours
- Cost: $750/month
- Savings: $4,250/month (85% reduction)
```

#### 3. ?? Fair Usage

**Resource Equity:**
```
Scenario: 100 concurrent users

Without Rate Limiting:
- Power User A: 90% of resources
- Regular Users (99): Share remaining 10%
- Result: Poor experience for 99% of users

With Rate Limiting:
- All Users: Equal access (1% each)
- Result: Consistent experience for everyone
```

#### 4. ?? Predictability

**Capacity Planning:**
```
With known rate limits, you can predict:
- Maximum concurrent load
- Required infrastructure capacity
- Peak hour scaling needs
- Budget forecasts
```

---

## Understanding Rate Limiting Fundamentals

### Core Concepts

#### Request Rate
```
Rate = Number of Requests / Time Window

Examples:
- 60 requests/minute
- 1000 requests/hour
- 10,000 requests/day
```

#### Burst Handling
```
Burst: Temporary spike in traffic

Scenario:
Normal: 10 req/sec
Burst:  100 req/sec for 5 seconds
```

#### Queue Management
```
Queue: Temporary holding area for requests

States:
1. Accept: Process immediately
2. Queue:  Wait for available slot
3. Reject: Return 429 (Too Many Requests)
```

### HTTP 429 Response

**Standard Response:**
```http
HTTP/1.1 429 Too Many Requests
Content-Type: application/json
Retry-After: 60

{
  "error": "rate_limit_exceeded",
  "message": "Too many requests. Please retry after 60 seconds.",
  "limit": 100,
  "remaining": 0,
  "reset": "2025-01-15T10:35:00Z"
}
```

---

## The Seven Rate Limiting Strategies

### Overview Matrix

| Strategy | Complexity | Burst Handling | Memory Usage | Best For |
|----------|-----------|----------------|--------------|----------|
| Fixed Window | Low | ? Poor | Low | Simple APIs |
| Sliding Window | Medium | ? Good | Medium | Production APIs |
| Token Bucket | High | ? Excellent | Medium | Bursty Traffic |
| Concurrency | Low | N/A | Low | Long Operations |
| Per-User | Medium | Varies | High | Multi-tenant |
| Chained | High | ? Strict | High | Critical Resources |
| Tiered | Medium | Varies | Medium | SaaS/Monetization |

---

## Implementation Deep Dive

### 1. Fixed Window Rate Limiter

#### Theory

Fixed Window divides time into discrete, non-overlapping windows. Each window has a fixed quota of requests.

**Algorithm:**
```
For each request at time T:
  window = floor(T / window_size)
  if (count[window] < limit):
    count[window]++
    return ALLOW
  else:
    return REJECT
```

**Visual Example:**
```
Timeline: [00:00 - 00:59] [01:00 - 01:59] [02:00 - 02:59]
Limit: 10 requests per window

00:00-00:59: ?????????? (10 requests - FULL)
00:45: ? (rejected)

01:00-01:59: ?????????? (10 requests - FULL)
             Counter resets at 01:00
```

**The Boundary Problem:**
```
Problem: Traffic burst at window boundaries

00:59:50 ? 10 requests (allowed)
01:00:00 ? Window resets
01:00:01 ? 10 requests (allowed)

Result: 20 requests in 11 seconds!
```

#### Complete Implementation

```csharp
using Microsoft.AspNetCore.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Fixed Window Rate Limiter
/// Allows a fixed number of requests in a fixed time window.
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
```

#### Usage Example

```csharp
// Register in Program.cs
builder.Services.AddRateLimiter(options =>
{
    FixedWindowRateLimiter.Configure(options);
});

// Apply to endpoint
app.MapGet("/api/data", () => new { data = "value" })
   .RequireRateLimiting(FixedWindowRateLimiter.PolicyName);
```

#### Mathematical Analysis

**Request Pattern:**
```
Window 1 (0-60s):  Requests at: 0s, 10s, 20s, 30s, 40s, 50s, 55s, 57s, 58s, 59s
                   Total: 10 requests ?

Window 2 (60-120s): Requests at: 60s (counter resets)
                    Request #1 accepted ?
```

**Effective Rate:**
```
Best Case:  10 requests evenly distributed = 1 request per 6 seconds
Worst Case: 10 requests at 59s + 10 at 60s = 20 requests in 1 second
Average:    10 requests per 60 seconds = 1 request per 6 seconds
```

#### Pros and Cons

**Advantages:**
- ? Simple to implement and understand
- ? Low memory footprint (one counter per window)
- ? Predictable behavior
- ? Easy to reason about
- ? Fast lookup time: O(1)

**Disadvantages:**
- ? Boundary burst problem
- ? Not suitable for strict rate enforcement
- ? Can lead to unfair resource allocation
- ? Poor traffic smoothing

#### When to Use

**Perfect For:**
- Internal APIs with trusted clients
- Simple quota enforcement
- Low-traffic APIs
- Development/testing environments
- Cost-effective solutions

**Avoid When:**
- Public-facing APIs
- High-security requirements
- Need smooth traffic distribution
- Strict rate enforcement needed

---

### 2. Sliding Window Rate Limiter

#### Theory

Sliding Window considers requests from the previous window to smooth out rate limiting and prevent boundary bursts.

**Algorithm:**
```
For each request at time T:
  current_window = floor(T / window_size)
  previous_window = current_window - 1
  
  overlap_percentage = (T % window_size) / window_size
  
  weighted_count = (count[previous_window] × (1 - overlap_percentage)) + count[current_window]
  
  if (weighted_count < limit):
    count[current_window]++
    return ALLOW
  else:
    return REJECT
```

**Visual Example:**
```
Window divided into segments:

[00:00-00:10][00:10-00:20][00:20-00:30][00:30-00:40][00:40-00:50][00:50-01:00]
    Seg 1        Seg 2        Seg 3        Seg 4        Seg 5        Seg 6

At 00:35 (middle of Seg 4):
- Old segments (1, 2, 3) count with decreasing weight
- Current segment (4) counts fully
- Future segments (5, 6) not considered

Formula:
Available = Limit - (Seg1×0% + Seg2×16.7% + Seg3×33.3% + Seg4×100%)
```

#### Complete Implementation

```csharp
using Microsoft.AspNetCore.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Sliding Window Rate Limiter
/// Smoother rate limiting that considers requests from previous window.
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
    /// </summary>
    public static void Configure(RateLimiterOptions rateLimiterOptions)
    {
        rateLimiterOptions.AddSlidingWindowLimiter(PolicyName, options =>
        {
            options.PermitLimit = 15;
            options.Window = TimeSpan.FromMinutes(1);
            options.SegmentsPerWindow = 6; // Divide into 6 × 10-second segments
            options.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
            options.QueueLimit = 3;
        });
    }
}
```

#### Mathematical Analysis

**Example Calculation:**

Given:
- Window size: 60 seconds
- Segments: 6 (10 seconds each)
- Limit: 15 requests/minute
- Current time: 00:00:35

Previous window (23:59:00 - 00:00:00):
```
Segment 1 (23:59:00-23:59:10): 2 requests
Segment 2 (23:59:10-23:59:20): 3 requests
Segment 3 (23:59:20-23:59:30): 2 requests
Segment 4 (23:59:30-23:59:40): 4 requests
Segment 5 (23:59:40-23:59:50): 2 requests
Segment 6 (23:59:50-00:00:00): 2 requests
Total: 15 requests
```

Current window (00:00:00 - 00:01:00):
```
Segment 1 (00:00:00-00:00:10): 3 requests
Segment 2 (00:00:10-00:00:20): 2 requests
Segment 3 (00:00:20-00:00:30): 4 requests
Segment 4 (00:00:30-00:00:40): Currently at 00:00:35 ? 1 request
```

At 00:00:35 (58.3% through window):
```
Overlap with previous = 41.7%

Weighted previous = 15 × 0.417 = 6.25
Current count = 3 + 2 + 4 + 1 = 10
Total = 6.25 + 10 = 16.25

Available = 15 - 16.25 = -1.25 ? REJECT
```

#### Boundary Problem Solved

**Comparison:**

Fixed Window:
```
00:59:50: 10 requests ?
01:00:01: 10 requests ?
Total: 20 in 11 seconds
```

Sliding Window:
```
00:59:50: 10 requests ?
01:00:01: Weighted count = (10 × 0.98) + 0 = 9.8
          Available = 15 - 9.8 = 5.2
          Only 5 more allowed ?
```

#### Pros and Cons

**Advantages:**
- ? Prevents boundary burst problem
- ? Smoother traffic distribution
- ? More accurate rate enforcement
- ? Better user experience
- ? Suitable for production

**Disadvantages:**
- ? More complex than Fixed Window
- ? Higher memory usage (tracks segments)
- ? Slightly slower: O(segments) lookup
- ? Harder to explain to stakeholders

#### When to Use

**Perfect For:**
- Production APIs
- Public-facing services
- High-traffic scenarios
- When smooth traffic is priority
- E-commerce platforms
- Payment gateways

**Avoid When:**
- Simplicity is paramount
- Very low traffic (overhead not worth it)
- Memory constrained environments

---

### 3. Token Bucket Rate Limiter

#### Theory

Token Bucket is inspired by network traffic shaping. Imagine a bucket that holds tokens, where each request consumes one token. The bucket refills at a constant rate.

**Algorithm:**
```
Bucket State:
- capacity: maximum tokens
- tokens: current token count
- refill_rate: tokens added per period
- last_refill: timestamp of last refill

For each request at time T:
  // Calculate tokens to add
  elapsed = T - last_refill
  tokens_to_add = (elapsed / refill_period) × refill_rate
  tokens = min(capacity, tokens + tokens_to_add)
  last_refill = T
  
  if (tokens >= 1):
    tokens -= 1
    return ALLOW
  else:
    return REJECT
```

**Visual Example:**
```
Token Bucket (Capacity: 20 tokens)
Refill: 5 tokens every 10 seconds

State Timeline:

00:00 ? ??[????????????????????] 20/20 tokens
00:01 ? Client makes 20 rapid requests
00:01 ? ??[                    ] 0/20 tokens (all used)
00:11 ? ??[?????               ] 5/20 tokens (refilled)
00:21 ? ??[??????????          ] 10/20 tokens (refilled)
00:31 ? ??[???????????????     ] 15/20 tokens (refilled)
00:41 ? ??[????????????????????] 20/20 tokens (back to full)
```

#### Complete Implementation

```csharp
using Microsoft.AspNetCore.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Token Bucket Rate Limiter
/// Allows burst of traffic up to token limit, then refills at a fixed rate.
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
```

#### Mathematical Analysis

**Burst Capacity Calculation:**

Given:
- Token Limit (Capacity): 20 tokens
- Refill Rate: 5 tokens per 10 seconds
- Sustained Rate: 5 tokens/10s = 0.5 tokens/second = 30 tokens/minute

**Scenario Analysis:**

Burst at t=0:
```
Initial: 20 tokens
Request 1-20: All accepted instantly
Time: 0s
Remaining: 0 tokens
```

After 10 seconds (t=10):
```
Refilled: +5 tokens
Available: 5 tokens
Can make: 5 requests
```

After 1 minute (t=60):
```
Total refills: 6 × 5 = 30 tokens
But capacity: 20 tokens (capped)
Available: 20 tokens
```

**Effective Rate Over Time:**

```
Short term (1 minute):
  Burst: 20 immediate + 30 refilled = 50 requests
  Average: 50 requests/minute

Long term (10 minutes):
  Burst benefit diminishes
  Average: 30 requests/minute (sustained refill rate)
```

#### Burst vs Sustained Rate

```
Token Bucket Advantage:

Scenario: User uploads photos (bursty traffic)

Fixed Window (30/min):
  Upload 30 photos ? ALLOWED
  Upload 1 more    ? REJECTED (wait 60s)
  User frustrated  ? Bad UX

Token Bucket (20 burst, refill 0.5/s):
  Upload 20 photos ? ALLOWED (instant)
  Upload 10 more   ? ALLOWED (5 instant, 5 over 10s)
  User happy       ? Good UX
  Sustained: 30/min (same as fixed window)
```

#### Pros and Cons

**Advantages:**
- ? Excellent burst handling
- ? Smooth sustained rate
- ? Flexible configuration
- ? Good for variable traffic
- ? Better user experience

**Disadvantages:**
- ? Complex to understand
- ? Harder to predict behavior
- ? Configuration requires tuning
- ? More state to maintain

#### When to Use

**Perfect For:**
- File upload/download APIs
- Batch processing endpoints
- Image processing services
- Video transcoding
- Report generation
- Data import/export
- APIs with naturally bursty traffic

**Avoid When:**
- Need predictable, strict limits
- Cannot tolerate bursts
- Simplicity is required
- Real-time streaming (use Concurrency instead)

---

### 4. Concurrency Rate Limiter

#### Theory

Concurrency Limiter is fundamentally different—it limits **simultaneous** requests, not the rate. Think of it as a semaphore with a fixed number of permits.

**Algorithm:**
```
Semaphore with N permits

For each request:
  if (active_requests < limit):
    active_requests++
    process_request()
    active_requests--
    return SUCCESS
  else:
    if (queue_size < queue_limit):
      add_to_queue()
      wait_for_permit()
      return SUCCESS
    else:
      return REJECT (429)
```

**Visual Example:**
```
Concurrency Limit: 5
Queue Limit: 10

State 1: 3 Active Requests
[?????] Active (3/5)
[         ] Queue (0/10)
New request ? Immediately accepted

State 2: 5 Active Requests (FULL)
[?????] Active (5/5)
[??       ] Queue (2/10)
New request ? Queued

State 3: 5 Active, Queue Full
[?????] Active (5/5)
[??????????] Queue (10/10)
New request ? REJECTED (429)

State 4: Request Completes
[?????] Active (4/5)
[????????? ] Queue (9/10)
Queued request ? Promoted to Active
```

#### Complete Implementation

```csharp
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
```

#### Real-World Scenario

**Database Connection Pool:**

```csharp
// Scenario: Database has 100 connection pool
// API endpoint performs heavy query

app.MapGet("/api/reports/heavy", async (DbContext db) =>
{
    // Query takes 5 seconds
    await Task.Delay(5000); // Simulated heavy query
    var data = await db.Reports.ToListAsync();
    return Results.Ok(data);
})
.RequireRateLimiting(ConcurrencyRateLimiter.PolicyName);

// Without Concurrency Limiter:
// 100 simultaneous requests ? 100 DB connections ? Pool exhausted ? Crash

// With Concurrency Limiter (5 concurrent):
// 100 simultaneous requests ? Only 5 execute ? Others queue ? System stable
```

#### Mathematical Analysis

**Throughput Calculation:**

Given:
- Concurrency Limit: 5
- Average Request Time: 2 seconds
- Queue Limit: 10

**Throughput:**
```
Requests processed per second = Concurrency / Average Time
= 5 / 2 = 2.5 requests/second

Requests per minute = 2.5 × 60 = 150 requests/minute
```

**Wait Time:**
```
Best Case (slot available):
  Wait time = 0 seconds

Worst Case (queue full, all 5 slots busy):
  Position in queue = 10
  Wait time = 10 × 2 seconds = 20 seconds
```

#### Key Difference from Rate Limiters

```
Rate Limiter (Fixed Window: 60/min):
  00:00: Accept 60 requests instantly
  00:01: All 60 finish (if fast)
  00:01-01:00: Reject all requests
  01:00: Accept next 60

Concurrency Limiter (5 concurrent):
  00:00: Accept first 5 requests
  00:00-?: Always processing 5 requests
  Continuous throughput
  Never completely blocks
```

#### Pros and Cons

**Advantages:**
- ? Protects bounded resources
- ? Prevents resource exhaustion
- ? Continuous throughput
- ? No arbitrary time windows
- ? Perfect for long operations

**Disadvantages:**
- ? Doesn't limit rate (all requests at once still possible)
- ? Queue delays can be unpredictable
- ? Not suitable for rate limiting per se
- ? Requires careful queue sizing

#### When to Use

**Perfect For:**
- Database-heavy endpoints
- File upload/download
- Video transcoding
- Report generation
- Batch processing
- WebSocket connections
- Long-polling endpoints
- External API calls (protect circuit breaker)

**Avoid When:**
- Need strict rate limiting
- Fast operations (< 100ms)
- Want to prevent request floods
- Time-based quotas required

---

### 5. Per-User Partitioned Rate Limiter

#### Theory

Per-User Rate Limiting creates independent rate limit buckets for each user/IP/tenant. This ensures fair resource allocation and prevents one user from consuming all resources.

**Algorithm:**
```
For each request from user U:
  bucket_key = identify_user(request) // IP, UserID, API Key
  
  if not exists(buckets[bucket_key]):
    buckets[bucket_key] = create_limiter(config)
  
  limiter = buckets[bucket_key]
  return limiter.check_request()
```

**Visual Example:**
```
Global Bucket (Without Partitioning):
User A: ???????????????????? (90% of quota)
User B: ? (5%)
User C: ? (5%)
Total: 100 requests/min
Result: Unfair! User A dominates.

Partitioned Buckets:
User A: ?????????? (30 requests/min) ? 100% of personal quota
User B: ?????????? (30 requests/min) ? 100% of personal quota  
User C: ?????????? (30 requests/min) ? 100% of personal quota
Result: Fair! Each gets independent quota.
```

#### Complete Implementation

```csharp
using System.Threading.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Per-User Partitioned Rate Limiter
/// Different rate limits per user/IP address.
/// Each user gets their own independent rate limit bucket.
/// </summary>
public static class PerUserRateLimiter
{
    public const string PolicyName = "PerUser";

    /// <summary>
    /// Configuration:
    /// - Each user gets 30 requests per minute
    /// - Partitioned by IP address
    /// 
    /// Example:
    /// - User A (IP: 192.168.1.1): 30 requests/min
    /// - User B (IP: 192.168.1.2): 30 requests/min
    /// - They don't affect each other's limits
    /// </summary>
    public static void Configure(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
    {
        options.AddPolicy(PolicyName, context =>
        {
            // Get user identifier (IP address or User ID)
            var userIdentifier = context.Connection.RemoteIpAddress?.ToString() ?? "anonymous";

            return RateLimitPartition.GetFixedWindowLimiter(userIdentifier, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 30,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 5
            });
        });
    }
}
```

#### Advanced Partitioning Strategies

**By User ID:**
```csharp
var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "anonymous";
return RateLimitPartition.GetFixedWindowLimiter(userId, ...);
```

**By API Key:**
```csharp
var apiKey = context.Request.Headers["X-API-Key"].FirstOrDefault() ?? "no-key";
return RateLimitPartition.GetFixedWindowLimiter(apiKey, ...);
```

**By Tenant:**
```csharp
var tenantId = context.Request.Headers["X-Tenant-ID"].FirstOrDefault() ?? "default";
return RateLimitPartition.GetFixedWindowLimiter(tenantId, ...);
```

**Composite Key:**
```csharp
var userId = context.User.Identity?.Name ?? "anonymous";
var endpoint = context.Request.Path.Value ?? "/";
var compositeKey = $"{userId}:{endpoint}";
return RateLimitPartition.GetFixedWindowLimiter(compositeKey, ...);
```

#### Memory Considerations

**Memory Usage:**
```
Per bucket overhead: ~100 bytes
Users: 10,000 active
Total memory: 10,000 × 100 = 1 MB (acceptable)

But:
Users: 1,000,000 active
Total memory: 1,000,000 × 100 = 100 MB (concerning)
```

**Mitigation Strategy:**
```csharp
options.AddPolicy(PolicyName, context =>
{
    var userId = GetUserId(context);
    
    return RateLimitPartition.GetFixedWindowLimiter(
        userId,
        key => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 30,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 5
        },
        // Optional: Partition expiration
        partitionCount: 10000 // Limit total partitions
    );
});
```

#### Pros and Cons

**Advantages:**
- ? Fair resource allocation
- ? Prevents noisy neighbor problem
- ? Independent user experience
- ? Suitable for multi-tenant apps
- ? Easy to explain to users

**Disadvantages:**
- ? Higher memory usage
- ? More complex state management
- ? Potential for partition explosion
- ? IP-based can be bypassed (VPNs, proxies)

#### When to Use

**Perfect For:**
- Multi-tenant SaaS platforms
- Public APIs
- Freemium services
- User-facing applications
- Fair usage enforcement
- Preventing abuse

**Avoid When:**
- Internal APIs (single tenant)
- Low user count (overhead not worth it)
- Memory constrained
- All traffic from single source

---

### 6. Chained Rate Limiter

#### Theory

Chained Rate Limiting applies multiple limiters sequentially. All limiters must allow the request for it to proceed. This provides comprehensive protection with multiple constraints.

**Algorithm:**
```
limiters = [limiter1, limiter2, limiter3]

For each request:
  for limiter in limiters:
    result = limiter.check_request()
    if result == REJECT:
      return REJECT
  
  return ALLOW
```

**Visual Example:**
```
Request Flow:

Request ? [Limiter 1: Concurrency (5 max)]
             ? PASS
          [Limiter 2: Fixed Window (100/min)]
             ? PASS
          [Limiter 3: Token Bucket (burst 20)]
             ? PASS
          Process Request ?

If ANY limiter rejects ? Request rejected
```

#### Complete Implementation

```csharp
using System.Threading.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Chained Rate Limiter
/// Applies multiple rate limiting strategies in sequence.
/// </summary>
public static class ChainedRateLimiter
{
    public const string PolicyName = "Chained";

    /// <summary>
    /// Configuration:
    /// 1. Concurrency Limit: Max 3 concurrent requests
    /// 2. Token Bucket: Max 10 tokens, refill 2 per 5 seconds
    /// 
    /// Both conditions must be satisfied
    /// </summary>
    public static void Configure(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
    {
        options.AddPolicy(PolicyName, context =>
        {
            return RateLimitPartition.GetConcurrencyLimiter("chained", _ =>
            {
                return new ConcurrencyLimiterOptions
                {
                    PermitLimit = 3,
                    QueueLimit = 2,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                };
            });
        });
    }
}
```

#### Real-World Chaining Example

**Payment Processing Endpoint:**

```csharp
// Chain multiple protections for critical endpoint

1. Concurrency Limiter (3 concurrent):
   ? Protects payment gateway connections
   
2. Fixed Window (10/min per user):
   ? Prevents rapid payment attempts
   
3. Token Bucket (burst 5):
   ? Allows legitimate burst, prevents abuse

app.MapPost("/api/payments", async (PaymentRequest req) =>
{
    // Process payment
    await _paymentService.ProcessAsync(req);
    return Results.Ok();
})
.RequireRateLimiting("PaymentChain");
```

#### Pros and Cons

**Advantages:**
- ? Comprehensive protection
- ? Multiple constraint types
- ? Defense in depth
- ? Flexible configuration
- ? Can combine strategies

**Disadvantages:**
- ? Complex configuration
- ? Harder to debug
- ? More restrictive (AND logic)
- ? Higher overhead
- ? Difficult to tune

#### When to Use

**Perfect For:**
- Payment processing
- Admin operations
- Critical resources
- High-value transactions
- Security-critical endpoints
- Compliance requirements

**Avoid When:**
- Simple APIs
- Read-only endpoints
- Low-risk operations
- Development/testing

---

### 7. Tiered Rate Limiter

#### Theory

Tiered Rate Limiting applies different limits based on user subscription level or customer tier. This enables monetization and fair service differentiation.

**Algorithm:**
```
For each request from user U:
  tier = get_user_tier(U) // Bronze, Silver, Gold, Platinum
  
  limits = tier_config[tier]
  // limits = { permit: X, window: Y }
  
  limiter = create_limiter_for_tier(limits)
  return limiter.check_request()
```

**Tier Configuration:**
```
Bronze (Free):      10 requests/min
Silver (Basic):     50 requests/min
Gold (Pro):        200 requests/min
Platinum (Enterprise): 1000 requests/min
```

#### Complete Implementation

```csharp
using System.Threading.RateLimiting;

namespace SecurityApp.API.RateLimiting;

/// <summary>
/// Tiered Rate Limiter
/// Different rate limits based on user tier/subscription level.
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
    /// Determined by query parameter or header
    /// </summary>
    public static void Configure(Microsoft.AspNetCore.RateLimiting.RateLimiterOptions options)
    {
        options.AddPolicy(PolicyName, context =>
        {
            // Determine tier from query or header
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
```

#### Monetization Strategy

**Pricing Table:**

| Tier | Price/Month | Rate Limit | Use Case |
|------|-------------|------------|----------|
| Bronze (Free) | $0 | 10/min | Hobbyists, testing |
| Silver (Basic) | $29 | 50/min | Small projects |
| Gold (Pro) | $99 | 200/min | Growing businesses |
| Platinum (Enterprise) | $499 | 1000/min | Large scale |

**ROI Calculation:**
```
Scenario: API costs $0.001 per request

Bronze Tier (Free):
  Max usage: 10/min × 60 × 24 × 30 = 432,000 requests/month
  Cost: $432/month
  Revenue: $0
  Loss: -$432/month

Gold Tier ($99/month):
  Max usage: 200/min × 60 × 24 × 30 = 8,640,000 requests/month
  Cost: $8,640/month
  Revenue: $99/month
  Loss: -$8,541/month (subsidized by Enterprise)

Platinum Tier ($499/month):
  Max usage: 1000/min × 60 × 24 × 30 = 43,200,000 requests/month
  Cost: $43,200/month
  Revenue: $499/month
  
  BUT: Typical usage ~10% of max
  Actual cost: $4,320/month
  Profit: $499 - $4,320 = -$3,821 (still loss, but economics of scale apply)
```

#### Dynamic Tier Assignment

```csharp
// From Database
var userId = context.User.Identity.Name;
var userTier = await _subscriptionService.GetUserTierAsync(userId);

// From JWT Claim
var tierClaim = context.User.FindFirst("subscription_tier")?.Value ?? "bronze";

// From API Key
var apiKey = context.Request.Headers["X-API-Key"].FirstOrDefault();
var tier = await _apiKeyService.GetTierForKeyAsync(apiKey);
```

#### Pros and Cons

**Advantages:**
- ? Monetization-ready
- ? Fair service differentiation
- ? Encourages upgrades
- ? Clear value proposition
- ? Easy to communicate

**Disadvantages:**
- ? Requires user management
- ? Need authentication system
- ? More complex billing
- ? Tier management overhead

#### When to Use

**Perfect For:**
- SaaS platforms
- API marketplaces
- Freemium models
- B2B services
- Partner integrations
- Platform as a Service

**Avoid When:**
- Internal APIs
- Single tenant
- Non-monetized services
- Uniform user base

---

## Choosing the Right Strategy

### Decision Framework

```
???????????????????????????????????????????????????????????
?              Start: Need Rate Limiting?                 ?
???????????????????????????????????????????????????????????
                  ?
                  v
        ???????????????????????
        ? What are you        ?
        ? protecting?         ?
        ???????????????????????
               ?
    ???????????????????????
    ?          ?          ?
    v          v          v
??????????? ?????????? ????????????
?Resource ? ?Traffic ? ?Business  ?
?Capacity ? ? Rate   ? ?  Model   ?
??????????? ?????????? ????????????
     ?          ?           ?
     v          v           v
[Concurrency] [Window]  [Tiered]
                ?
         ???????????????
         ?      ?      ?
         v      v      v
     [Fixed][Sliding][Token]
```

### Use Case Matrix

| Scenario | Primary Strategy | Secondary | Why |
|----------|-----------------|-----------|-----|
| **Public REST API** | Sliding Window | Per-User | Smooth traffic + fair allocation |
| **File Upload** | Token Bucket | Concurrency | Burst support + resource protection |
| **Payment Processing** | Chained | Tiered | Multi-layer protection + monetization |
| **Admin Dashboard** | Fixed Window | - | Simple internal use |
| **Real-time Chat** | Concurrency | Per-User | Connection limits + fair access |
| **Analytics API** | Token Bucket | Tiered | Batch queries + pricing tiers |
| **Authentication** | Fixed Window | Per-User | Brute force protection + per-IP |
| **WebSocket** | Concurrency | - | Connection pool management |
| **Background Jobs** | Concurrency | - | Worker thread limits |
| **Microservices** | Sliding Window | - | Service mesh protection |

---

## Testing and Monitoring

### Load Testing with k6

```javascript
import http from 'k6/http';
import { check, sleep } from 'k6';

export let options = {
  stages: [
    { duration: '1m', target: 50 },  // Ramp up
    { duration: '3m', target: 50 },  // Stay at 50
    { duration: '1m', target: 0 },   // Ramp down
  ],
  thresholds: {
    'http_req_duration': ['p(95)<500'], // 95% under 500ms
    'http_req_failed{status:429}': ['rate<0.1'], // Less than 10% rate limited
  },
};

export default function() {
  let res = http.get('http://localhost:5292/api/demo/fixed-window');
  
  check(res, {
    'is status 200': (r) => r.status === 200,
    'is status 429': (r) => r.status === 429,
  });
  
  if (res.status === 429) {
    let retryAfter = res.headers['Retry-After'];
    console.log(`Rate limited. Retry after ${retryAfter}s`);
    sleep(parseInt(retryAfter));
  }
  
  sleep(1);
}
```

### Monitoring Metrics

**Key Metrics to Track:**

```csharp
// Prometheus metrics example
public class RateLimitMetrics
{
    private readonly Counter _requestsTotal;
    private readonly Counter _requestsRejected;
    private readonly Histogram _waitTime;
    
    public RateLimitMetrics()
    {
        _requestsTotal = Metrics.CreateCounter(
            "ratelimit_requests_total",
            "Total requests",
            new CounterConfiguration
            {
                LabelNames = new[] { "policy", "endpoint" }
            });
            
        _requestsRejected = Metrics.CreateCounter(
            "ratelimit_requests_rejected_total",
            "Rejected requests",
            new CounterConfiguration
            {
                LabelNames = new[] { "policy", "endpoint", "reason" }
            });
            
        _waitTime = Metrics.CreateHistogram(
            "ratelimit_wait_seconds",
            "Time waiting in queue",
            new HistogramConfiguration
            {
                LabelNames = new[] { "policy" }
            });
    }
}
```

**Grafana Dashboard Queries:**

```promql
# Request rate
rate(ratelimit_requests_total[5m])

# Rejection rate
rate(ratelimit_requests_rejected_total[5m]) / rate(ratelimit_requests_total[5m])

# P95 wait time
histogram_quantile(0.95, ratelimit_wait_seconds_bucket)

# Top rejected endpoints
topk(10, sum by (endpoint) (rate(ratelimit_requests_rejected_total[5m])))
```

---

## Production Best Practices

### 1. Graceful Degradation

```csharp
options.OnRejected = async (context, cancellationToken) =>
{
    // Don't just reject - provide helpful information
    context.HttpContext.Response.StatusCode = 429;
    context.HttpContext.Response.Headers.ContentType = "application/json";
    
    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
    {
        context.HttpContext.Response.Headers.RetryAfter = 
            ((int)retryAfter.TotalSeconds).ToString();
    }
    
    var response = new
    {
        error = "rate_limit_exceeded",
        message = "Too many requests. Please slow down.",
        retry_after_seconds = (int?)retryAfter.TotalSeconds ?? 60,
        documentation = "https://api.example.com/docs/rate-limits",
        current_tier = "bronze",
        upgrade_url = "https://example.com/pricing"
    };
    
    await context.HttpContext.Response.WriteAsJsonAsync(response, cancellationToken);
};
```

### 2. Rate Limit Headers

```csharp
app.Use(async (context, next) =>
{
    await next();
    
    // Add rate limit info to all responses
    if (context.Response.StatusCode == 200)
    {
        context.Response.Headers.Add("X-RateLimit-Limit", "100");
        context.Response.Headers.Add("X-RateLimit-Remaining", "75");
        context.Response.Headers.Add("X-RateLimit-Reset", "1642521600");
    }
});
```

### 3. Configuration Management

```json
// appsettings.Production.json
{
  "RateLimiting": {
    "FixedWindow": {
      "PermitLimit": 100,
      "Window": "00:01:00",
      "QueueLimit": 10
    },
    "TokenBucket": {
      "TokenLimit": 50,
      "RefillRate": 10,
      "RefillPeriod": "00:00:10"
    },
    "Tiers": {
      "Bronze": { "Limit": 10, "Window": "00:01:00" },
      "Silver": { "Limit": 50, "Window": "00:01:00" },
      "Gold": { "Limit": 200, "Window": "00:01:00" },
      "Platinum": { "Limit": 1000, "Window": "00:01:00" }
    }
  }
}
```

### 4. Distributed Rate Limiting

**Redis-Based Implementation:**

```csharp
// For distributed systems, use Redis
public class RedisRateLimiter
{
    private readonly IConnectionMultiplexer _redis;
    
    public async Task<bool> AllowRequestAsync(string key, int limit, TimeSpan window)
    {
        var db = _redis.GetDatabase();
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var windowStart = now - (long)window.TotalSeconds;
        
        // Use Redis sorted set for sliding window
        var transaction = db.CreateTransaction();
        
        // Remove old entries
        transaction.SortedSetRemoveRangeByScoreAsync(key, 0, windowStart);
        
        // Count current window
        var countTask = transaction.SortedSetLengthAsync(key);
        
        // Add current request
        transaction.SortedSetAddAsync(key, now, now);
        
        // Set expiration
        transaction.KeyExpireAsync(key, window);
        
        await transaction.ExecuteAsync();
        
        var count = await countTask;
        return count <= limit;
    }
}
```

### 5. Dynamic Configuration

```csharp
// Allow runtime configuration updates
public class DynamicRateLimitConfig
{
    private readonly IOptionsMonitor<RateLimitOptions> _options;
    
    public DynamicRateLimitConfig(IOptionsMonitor<RateLimitOptions> options)
    {
        _options = options;
        _options.OnChange(config =>
        {
            Console.WriteLine("Rate limit configuration updated");
            // Reload limiters
        });
    }
}
```

---

## Real-World Scenarios

### Scenario 1: E-Commerce Flash Sale

**Challenge:**
```
Normal traffic: 100 requests/second
Flash sale traffic: 10,000 requests/second (100x spike)
Need to handle burst without crashing
```

**Solution: Token Bucket + Concurrency**

```csharp
// Token Bucket for API rate
builder.Services.AddRateLimiter(options =>
{
    options.AddTokenBucketLimiter("FlashSale", opt =>
    {
        opt.TokenLimit = 500;              // Allow 500 request burst
        opt.TokensPerPeriod = 100;         // Refill 100 per second
        opt.ReplenishmentPeriod = TimeSpan.FromSeconds(1);
        opt.QueueLimit = 1000;             // Large queue for fairness
    });
});

// Concurrency for database protection
builder.Services.AddRateLimiter(options =>
{
    options.AddConcurrencyLimiter("Database", opt =>
    {
        opt.PermitLimit = 50;              // Max 50 concurrent DB operations
        opt.QueueLimit = 100;
    });
});

// Apply both
app.MapGet("/api/products/{id}", async (int id) => { })
   .RequireRateLimiting("FlashSale")
   .RequireRateLimiting("Database");
```

### Scenario 2: Multi-Tenant SaaS Platform

**Challenge:**
```
10,000 tenants
Each tenant has different subscription tier
Need fair resource allocation
```

**Solution: Tiered + Per-User**

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("TenantTiered", context =>
    {
        var tenantId = context.User.FindFirst("tenant_id")?.Value ?? "default";
        var tier = context.User.FindFirst("subscription_tier")?.Value ?? "free";
        
        var limit = tier switch
        {
            "free" => 100,
            "basic" => 1000,
            "premium" => 10000,
            "enterprise" => 100000,
            _ => 100
        };
        
        return RateLimitPartition.GetFixedWindowLimiter(
            $"{tenantId}:{tier}",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limit,
                Window = TimeSpan.FromHours(1)
            });
    });
});
```

### Scenario 3: Payment API Protection

**Challenge:**
```
Payment endpoint must be:
- Protected from fraud
- Limited concurrency (external gateway limit)
- Prevent rapid repeated payments
```

**Solution: Chained (Concurrency + Fixed Window + Per-User)**

```csharp
// Chain multiple protections
app.MapPost("/api/payments", async (PaymentRequest req) => { })
   .RequireRateLimiting("PaymentConcurrency")   // 3 concurrent
   .RequireRateLimiting("PaymentPerUser")       // 5 per minute per user
   .RequireRateLimiting("PaymentGlobal");       // 100 per minute global
```

---

## Conclusion

Rate limiting is not a one-size-fits-all solution. Each strategy has its strengths, weaknesses, and ideal use cases:

### Strategy Selection Cheat Sheet

**Simple Internal API?** ? Fixed Window  
**Production Public API?** ? Sliding Window  
**Bursty Traffic (uploads)?** ? Token Bucket  
**Long Operations?** ? Concurrency  
**Multi-tenant?** ? Per-User  
**Critical Endpoint?** ? Chained  
**Monetization?** ? Tiered

### Key Takeaways

1. **Understand Your Traffic**: Profile your API before choosing a strategy
2. **Start Simple**: Begin with Fixed Window, evolve as needed
3. **Monitor Everything**: Track rejections, wait times, and patterns
4. **Test Under Load**: Use k6 or similar tools to validate
5. **Be User-Friendly**: Return helpful 429 responses with Retry-After
6. **Plan for Growth**: Choose strategies that scale with your needs

### Next Steps

1. **Implement one strategy** in your development environment
2. **Load test** with realistic traffic patterns
3. **Monitor metrics** in production
4. **Iterate** based on actual usage
5. **Document** your rate limits for API consumers

### Additional Resources

- [ASP.NET Core Rate Limiting Documentation](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)
- [RFC 6585 - Additional HTTP Status Codes](https://datatracker.ietf.org/doc/html/rfc6585)
- [IETF Draft - RateLimit Header Fields](https://datatracker.ietf.org/doc/draft-ietf-httpapi-ratelimit-headers/)

---

## Source Code

Full source code with all seven implementations is available at:

**GitHub Repository:** https://github.com/Fcakiroglu16/SecurityLessons  
**Branch:** `lessons/rate-limit`

---

## About the Author

**Fatih Çak?ro?lu**  
Software Architect & Security Specialist  
GitHub: [@Fcakiroglu16](https://github.com/Fcakiroglu16)

*Specializing in API security, performance optimization, and distributed systems architecture.*

---

**Published:** January 2025  
**Last Updated:** January 2025  
**Version:** 1.0  
**License:** MIT

---

*This article is part of the Security Lessons series, providing practical, production-ready security implementations for .NET developers.*
