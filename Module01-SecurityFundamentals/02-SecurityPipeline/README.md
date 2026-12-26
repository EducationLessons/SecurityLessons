# 1.2 Security pipeline: middleware order, ClaimsPrincipal, HttpContext.User

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/aspnet-core-security-pipeline-middleware-order-and-claimsprincipal/554

One API with the same login check in a wrong and in a right place of the middleware pipeline.

**Module 1: Security Fundamentals, lesson 2**

## Which file is about what

| File | Topic |
|---|---|
| `SecurityPipeline.Api/Program.cs` | Middleware order, building a `ClaimsPrincipal` at login, reading `HttpContext.User` |
| `SecurityPipeline.Api/MembersOnlyExtensions.cs` | A small middleware that stops anonymous requests |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `SecurityPipeline.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `SecurityPipeline.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `SecurityPipeline.Api/Program.cs` | Register the services. A cookie remembers who the user is. |
| 2 | `SecurityPipeline.Api/Program.cs` | The order of these lines is the order in which a request passes through them. |
| 3 | `SecurityPipeline.Api/MembersOnlyExtensions.cs` | A middleware: it can stop the request (return) or pass it on (next). |
| 4 | `SecurityPipeline.Api/Program.cs` | Login builds a ClaimsPrincipal: claims go into an identity, the identity goes into a principal. |
| 5 | `SecurityPipeline.Api/Program.cs` | HttpContext.User is never null. Without a login it is an empty, anonymous user. |
| 6 | `SecurityPipeline.Api/Program.cs` | The same check in two places of the pipeline. |
| 7 | `SecurityPipeline.Api/Program.cs` | UseAuthorization answers 401 (who are you?) or 403 (I know you, but no). |
