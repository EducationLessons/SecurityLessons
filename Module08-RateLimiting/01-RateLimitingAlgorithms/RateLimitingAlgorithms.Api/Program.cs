using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddRateLimiter(options =>
{
    // 1- Fixed window: 5 requests in each block of 10 seconds. Then the counter goes back to zero.
    options.AddFixedWindowLimiter("fixed", o =>
    {
        o.PermitLimit = 5;
        o.Window = TimeSpan.FromSeconds(10);
    });

    // 2- Sliding window: 5 requests in the last 10 seconds, looked at in 5 steps of 2 seconds.
    options.AddSlidingWindowLimiter("sliding", o =>
    {
        o.PermitLimit = 5;
        o.Window = TimeSpan.FromSeconds(10);
        o.SegmentsPerWindow = 5;
    });

    // 3- Token bucket: 5 tokens at the start, one new token every 2 seconds. Each request takes one.
    options.AddTokenBucketLimiter("bucket", o =>
    {
        o.TokenLimit = 5;
        o.TokensPerPeriod = 1;
        o.ReplenishmentPeriod = TimeSpan.FromSeconds(2);
    });

    // 4- Concurrency: at most 2 requests at the same time, 1 more may wait.
    options.AddConcurrencyLimiter("concurrency", o =>
    {
        o.PermitLimit = 2;
        o.QueueLimit = 1;
        o.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    // 5- The answer for refused requests: 429, and when to try again. The default is 503 without a hint.
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, cancellationToken) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString();
        }

        return ValueTask.CompletedTask;
    };
});

var app = builder.Build();

app.UseRateLimiter();

app.MapDefaultEndpoints();

// 6- Each endpoint chooses its limiter by name.
app.MapGet("/fixed", () => "OK").RequireRateLimiting("fixed");
app.MapGet("/sliding", () => "OK").RequireRateLimiting("sliding");
app.MapGet("/bucket", () => "OK").RequireRateLimiting("bucket");
app.MapGet("/concurrency", async () =>
{
    await Task.Delay(1000); // slow work, for example a report
    return "OK";
}).RequireRateLimiting("concurrency");

app.Run();
