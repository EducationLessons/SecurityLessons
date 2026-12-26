# 4.3 Hands-on: issue, validate and break tokens

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/break-jwt-tokens-on-purpose-dotnet-user-jwts-and-a-token-lab/568

Create test tokens with `dotnet user-jwts`, then break signed tokens in six ways, once with a secret and once with a key pair.

**Module 4: JWT Signing: Symmetric vs Asymmetric, lesson 3**

## Which file is about what

| File | Topic |
|---|---|
| `BreakingTokens.Api/Program.cs` | An API that takes its token settings from `dotnet user-jwts` |
| `BreakingTokens.Api/TokenLab.cs` | Six attacks on a token, for HS256 and RS256 |
| `BreakingTokens.Api/appsettings.Development.json` | Issuer and audience, written by `dotnet user-jwts` |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `BreakingTokens.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `BreakingTokens.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

Create the signing key and a token once, in the folder `BreakingTokens.Api`: `dotnet user-jwts create --name ali --claim role=customer`

```bash
aspire start
```

Then send the requests in `requests.http`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `BreakingTokens.Api/Program.cs` | No options here: "dotnet user-jwts" writes issuer and audience into appsettings.Development.json |
| 2 | `BreakingTokens.Api/Program.cs` | Call this endpoint with a token from "dotnet user-jwts create". |
| 3 | `BreakingTokens.Api/Program.cs` | The lab: create one good token, break it in six ways, and check each one. |
| 4 | `BreakingTokens.Api/TokenLab.cs` | HS256 signs and checks with one secret. RS256 signs with the private key and checks with the public one. |
| 5 | `BreakingTokens.Api/TokenLab.cs` | The good token and its broken copies. |
| 6 | `BreakingTokens.Api/TokenLab.cs` | Check every token with the same rules. |
