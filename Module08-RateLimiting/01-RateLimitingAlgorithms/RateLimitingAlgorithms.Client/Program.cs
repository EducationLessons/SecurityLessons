using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
var app = builder.Build();
app.MapDefaultEndpoints();

// No resilience here: a retry would hide the refused requests.
var http = new HttpClient { BaseAddress = new Uri("http://localhost:5801") };

// 7- One request every 500 milliseconds, one after the other.
app.MapGet("/steady/{limiter}", async (string limiter, int count) =>
{
    var lines = new List<string>();
    var watch = Stopwatch.StartNew();
    for (var i = 0; i < count; i++)
    {
        lines.Add($"{watch.Elapsed.TotalSeconds:0.0}s {await SendAsync(limiter)}");
        await Task.Delay(500);
    }

    return lines;
});

// 8- The weak point of the fixed window: many requests around the border of two windows. Takes about 25 seconds.
app.MapGet("/border/{limiter}", async (string limiter) =>
{
    // Use up the limit, then wait for the first success: now a new window has just started.
    while (await SendAsync(limiter) == "200") { }
    while (await SendAsync(limiter) != "200") await Task.Delay(100);

    await Task.Delay(8000);
    var beforeTheBorder = await SendManyAsync(limiter, 4);
    await Task.Delay(2500);
    var afterTheBorder = await SendManyAsync(limiter, 5);
    return new { beforeTheBorder, afterTheBorder };
});

// 9- All requests at the same moment.
app.MapGet("/together/{limiter}", (string limiter, int count) =>
    SendManyAsync(limiter, count));

app.Run();

Task<string[]> SendManyAsync(string limiter, int count) =>
    Task.WhenAll(Enumerable.Range(0, count).Select(_ => SendAsync(limiter)));

async Task<string> SendAsync(string limiter)
{
    var response = await http.GetAsync(limiter);
    var retryAfter = response.Headers.RetryAfter is { } value ? $", Retry-After: {value}" : "";
    return $"{(int)response.StatusCode}{retryAfter}";
}
