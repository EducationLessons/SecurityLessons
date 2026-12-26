# 1.1 OWASP Top 10 & OWASP API Security Top 10

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/owasp-top-10-and-api-security-top-10-in-aspnet-core/553

One API with four security bugs (`/vulnerable`) and the fixed version of each (`/secure`).

**Module 1: Security Fundamentals, lesson 1**

## Which file is about what

| File | Topic |
|---|---|
| `OwaspTop10.Api/VulnerableEndpoints.cs` | The four bugs: API1 (another user's order), API3 (role and password hash), API4 (no page limit), A10 (exception details leak) |
| `OwaspTop10.Api/SecureEndpoints.cs` | The fix for each of the four bugs |
| `OwaspTop10.Api/Program.cs` | A10 fix: `AddProblemDetails` and `UseExceptionHandler`; registers both endpoint groups |
| `OwaspTop10.Api/ShopData.cs` | Sample orders and users. The `User` entity with `Role` and `PasswordHash` is the subject of API3 |
| `OwaspTop10.Api/ReportService.cs` | Throws the error used for A10 |
| `requests.http` | The attack requests, numbered like the code |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `OwaspTop10.AppHost/AppHost.cs` | Starts the API with Aspire (http://localhost:5101) |
| `OwaspTop10.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then send the requests in `requests.http`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...). So do the requests in `requests.http`.

| # | File | What to show |
|---|---|---|
| 1 | `OwaspTop10.AppHost/AppHost.cs` | Aspire starts the API |
| 2 | `OwaspTop10.Api/Program.cs` | The two endpoint groups |
| 3 | `OwaspTop10.Api/ShopData.cs` | Orders of ali and veli, the `User` entity |
| 4 | `OwaspTop10.Api/VulnerableEndpoints.cs` | API1: ali reads veli's order |
| 5 | `OwaspTop10.Api/SecureEndpoints.cs` | API1 fix: owner check |
| 6 | `OwaspTop10.Api/VulnerableEndpoints.cs` | API3: ali becomes admin |
| 7 | `OwaspTop10.Api/SecureEndpoints.cs` | API3 fix: request and response records |
| 8 | `OwaspTop10.Api/SecureEndpoints.cs` | API3 fix: the endpoint |
| 9 | `OwaspTop10.Api/VulnerableEndpoints.cs` | API4: no page limit |
| 10 | `OwaspTop10.Api/SecureEndpoints.cs` | API4 fix: `Math.Clamp` |
| 11 | `OwaspTop10.Api/ReportService.cs` | The error we trigger |
| 12 | `OwaspTop10.Api/VulnerableEndpoints.cs` | A10: the exception goes to the caller |
| 13 | `OwaspTop10.Api/SecureEndpoints.cs` | A10 fix: no try/catch |
| 14 | `OwaspTop10.Api/Program.cs` | A10 fix: `UseExceptionHandler` |
