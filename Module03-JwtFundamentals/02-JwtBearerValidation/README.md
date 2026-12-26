# 3.2 JwtBearer setup and TokenValidationParameters

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/jwtbearer-setup-and-tokenvalidationparameters-in-aspnet-core/563

An API that accepts one good token and refuses four bad ones, each for a different reason.

**Module 3: JWT Fundamentals, lesson 2**

## Which file is about what

| File | Topic |
|---|---|
| `JwtBearerValidation.Api/Program.cs` | `AddJwtBearer` with issuer, audience, key, lifetime and algorithm |
| `JwtBearerValidation.Api/TokenFactory.cs` | Creates a valid token, or one with exactly one mistake |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `JwtBearerValidation.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `JwtBearerValidation.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `JwtBearerValidation.Api/Program.cs` | Keep the claim names as they are in the token: "name", "role", "sub". |
| 2 | `JwtBearerValidation.Api/Program.cs` | Four questions for every token. |
| 3 | `JwtBearerValidation.Api/Program.cs` | Accept only the algorithm you use, and say where name and role are. |
| 4 | `JwtBearerValidation.Api/TokenFactory.cs` | Each kind breaks one rule. |
| 5 | `JwtBearerValidation.Api/Program.cs` | A test token: valid, or with exactly one mistake. |
| 6 | `JwtBearerValidation.Api/Program.cs` | The handler has checked the token before this code runs. |
