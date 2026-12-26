# 9.3 SQL injection, SSRF and open redirect

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/sql-injection-ssrf-and-open-redirect-in-aspnet-core/590

Three bugs with the same reason: the app trusts a text from the user. Each one is attacked and then fixed.

**Module 9: Web Vulnerabilities & Hardening, lesson 3**

## Which file is about what

| File | Topic |
|---|---|
| `InjectionAndSsrf.Api/SqlEndpoints.cs` | SQL injection: a text put together by hand, and parameters |
| `InjectionAndSsrf.Api/PreviewEndpoints.cs` | SSRF: the server opens any address, and a list of allowed hosts |
| `InjectionAndSsrf.Api/RedirectEndpoints.cs` | Open redirect: any target, and only local ones |
| `InjectionAndSsrf.Api/Program.cs` | The HTTP client without redirects, and the internal address that the attacker wants |
| `InjectionAndSsrf.Api/ShopDbContext.cs` | Three products, one of them secret |
| `InjectionAndSsrf.Partner/Program.cs` | A partner website, with a redirect that leads into our network |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `InjectionAndSsrf.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `InjectionAndSsrf.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `InjectionAndSsrf.Api/SqlEndpoints.cs` | The bug: the input becomes a part of the SQL text. FromSqlRaw does not protect a finished string. |
| 2 | `InjectionAndSsrf.Api/SqlEndpoints.cs` | The fix: LINQ, or FromSql with an interpolated string. Both send the input as a parameter. |
| 3 | `InjectionAndSsrf.Api/Program.cs` | An internal address. It is meant only for programs on this server. |
| 4 | `InjectionAndSsrf.Api/PreviewEndpoints.cs` | The bug: our server opens every address that the user names, also internal ones. |
| 5 | `InjectionAndSsrf.Api/Program.cs` | For addresses that come from users: do not follow redirects, wait only a short time, read only a little. |
| 6 | `InjectionAndSsrf.Api/PreviewEndpoints.cs` | The only places from which we load previews. |
| 7 | `InjectionAndSsrf.Api/PreviewEndpoints.cs` | The fix: a list of allowed hosts, and a client that does not follow redirects. |
| 8 | `InjectionAndSsrf.Api/RedirectEndpoints.cs` | The bug: after the login the user lands wherever the link says. |
| 9 | `InjectionAndSsrf.Api/RedirectEndpoints.cs` | The fix: only addresses inside our own app. Everything else goes to the start page. |
