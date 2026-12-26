# 3.3 Access tokens, refresh tokens and revocation

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/access-tokens-refresh-tokens-and-revocation-in-aspnet-core/564

A short access token, a refresh token that works only once, theft detection and logout.

**Module 3: JWT Fundamentals, lesson 3**

## Which file is about what

| File | Topic |
|---|---|
| `RefreshTokens.Api/AccessTokens.cs` | Creates the short-lived access token; the list of revoked token ids |
| `RefreshTokens.Api/RefreshTokenStore.cs` | One-time refresh tokens, reuse detection, revocation |
| `RefreshTokens.Api/Program.cs` | Login, refresh, logout and the check of revoked access tokens |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `RefreshTokens.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `RefreshTokens.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `RefreshTokens.Api/AccessTokens.cs` | The access token lives only 20 seconds here, so that you can watch it expire. 5 to 15 minutes is usual. |
| 2 | `RefreshTokens.Api/RefreshTokenStore.cs` | A refresh token is not a JWT. It is a random value, and the server remembers its hash. |
| 3 | `RefreshTokens.Api/RefreshTokenStore.cs` | Each refresh token works once. A second use means that somebody copied it. |
| 4 | `RefreshTokens.Api/Program.cs` | Login: a short access token for the API and a long refresh token for the next access token. |
| 5 | `RefreshTokens.Api/Program.cs` | Refresh: the old refresh token is used up, and the client gets a new pair. |
| 6 | `RefreshTokens.Api/Program.cs` | Logout: end the refresh tokens of this login, and also this access token. |
| 7 | `RefreshTokens.Api/Program.cs` | Optional: refuse an access token before its time is over. This costs one lookup per request. |
