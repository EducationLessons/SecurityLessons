# 8.1 Rate limiting middleware: four algorithms, 429 and Retry-After

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/rate-limiting-algorithms-in-aspnet-core-measured/585

Four endpoints with four limiters, and a client that shows how each one behaves over time.

**Module 8: Rate Limiting & Throttling, lesson 1**

## Which file is about what

| File | Topic |
|---|---|
| `RateLimitingAlgorithms.Api/Program.cs` | The four limiters and the answer for refused requests |
| `RateLimitingAlgorithms.Client/Program.cs` | Sends requests steadily, around a window border, or all together |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `RateLimitingAlgorithms.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `RateLimitingAlgorithms.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then send the requests in `requests.http`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `RateLimitingAlgorithms.Api/Program.cs` | Fixed window: 5 requests in each block of 10 seconds. Then the counter goes back to zero. |
| 2 | `RateLimitingAlgorithms.Api/Program.cs` | Sliding window: 5 requests in the last 10 seconds, looked at in 5 steps of 2 seconds. |
| 3 | `RateLimitingAlgorithms.Api/Program.cs` | Token bucket: 5 tokens at the start, one new token every 2 seconds. Each request takes one. |
| 4 | `RateLimitingAlgorithms.Api/Program.cs` | Concurrency: at most 2 requests at the same time, 1 more may wait. |
| 5 | `RateLimitingAlgorithms.Api/Program.cs` | The answer for refused requests: 429, and when to try again. The default is 503 without a hint. |
| 6 | `RateLimitingAlgorithms.Api/Program.cs` | Each endpoint chooses its limiter by name. |
| 7 | `RateLimitingAlgorithms.Client/Program.cs` | One request every 500 milliseconds, one after the other. |
| 8 | `RateLimitingAlgorithms.Client/Program.cs` | The weak point of the fixed window: many requests around the border of two windows. Takes about 25 seconds. |
| 9 | `RateLimitingAlgorithms.Client/Program.cs` | All requests at the same moment. |
