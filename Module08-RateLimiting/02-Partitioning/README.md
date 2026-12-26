# 8.2 Partitioning rate limits by IP address, user and API key

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/partitioned-rate-limiting-by-ip-address-user-and-api-key/586

Partners, logged-in users and strangers get their own counters and their own limits.

**Module 8: Rate Limiting & Throttling, lesson 2**

## Which file is about what

| File | Topic |
|---|---|
| `Partitioning.Api/Program.cs` | The partition rules, a typical mistake, and the order of the middleware |
| `Partitioning.Api/ApiKeyHandler.cs` | Checks the API key and adds the plan of the partner |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `Partitioning.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `Partitioning.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `Partitioning.Api/ApiKeyHandler.cs` | Checks the API key and adds the plan of the partner. The keys are in the code only for this lesson. |
| 2 | `Partitioning.Api/Program.cs` | The partition key decides who shares a counter. The user is already known here. |
| 3 | `Partitioning.Api/Program.cs` | A typical mistake: the key comes from the request and nobody has checked it. |
| 4 | `Partitioning.Api/Program.cs` | The order matters: without the user, everybody would be counted by IP address. |
