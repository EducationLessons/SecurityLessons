# 8.3 Rate limits for several instances: Redis and gateway

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/distributed-rate-limiting-with-redis-in-aspnet-core/587

Two instances of one API. The limit in memory is doubled, the limit in Redis is exact.

**Module 8: Rate Limiting & Throttling, lesson 3**

## Which file is about what

| File | Topic |
|---|---|
| `DistributedRateLimiting.Api/RedisFixedWindow.cs` | A small fixed window limiter that counts in Redis |
| `DistributedRateLimiting.Api/Program.cs` | The same limit twice: in memory and in Redis |
| `DistributedRateLimiting.AppHost/AppHost.cs` | Redis and two instances of the API |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `DistributedRateLimiting.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

Docker must be running, because Redis runs in a container.

```bash
aspire start
```

Then send the requests in `requests.http`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `DistributedRateLimiting.AppHost/AppHost.cs` | Two instances of the same API behind one address. Aspire spreads the connections over them. |
| 2 | `DistributedRateLimiting.Api/Program.cs` | The normal limiter counts in the memory of this one process. |
| 3 | `DistributedRateLimiting.Api/RedisFixedWindow.cs` | Redis runs a script as one step: count, and start the clock with the first request. |
| 4 | `DistributedRateLimiting.Api/RedisFixedWindow.cs` | A decision: when Redis is down, let the request pass. For a login you would refuse it. |
| 5 | `DistributedRateLimiting.Api/Program.cs` | The same limit, but all instances ask the same counter in Redis. |
