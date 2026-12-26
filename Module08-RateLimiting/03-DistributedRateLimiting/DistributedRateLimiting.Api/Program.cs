using DistributedRateLimiting.Api;
using Microsoft.AspNetCore.RateLimiting;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRedisClient("redis");

// 2- The normal limiter counts in the memory of this one process.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("memory", o =>
    {
        o.PermitLimit = 5;
        o.Window = TimeSpan.FromSeconds(30);
    });
});
builder.Services.AddSingleton<RedisFixedWindow>();

var app = builder.Build();

app.UseRateLimiter();

app.MapDefaultEndpoints();

var instance = $"process {Environment.ProcessId}";

app.MapGet("/memory", () => instance).RequireRateLimiting("memory");

// 5- The same limit, but all instances ask the same counter in Redis.
app.MapGet("/redis", () => instance).AddEndpointFilter(async (context, next) =>
{
    var http = context.HttpContext;
    var limiter = http.RequestServices.GetRequiredService<RedisFixedWindow>();
    var client = http.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    var retryAfter = await limiter.TryAcquireAsync($"rate:orders:{client}", limit: 5, window: TimeSpan.FromSeconds(30));
    if (retryAfter is null)
    {
        return await next(context);
    }

    http.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.Value.TotalSeconds).ToString();
    return Results.StatusCode(StatusCodes.Status429TooManyRequests);
});

app.Run();
