# 2.3 ASP.NET Core Identity: password hashing, lockout, 2FA

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/aspnet-core-identity-password-hashing-lockout-and-2fa/559

Register, log in, lock an account after wrong passwords, and add a second step with an authenticator app.

**Module 2: Authentication Basics & API Key Auth, lesson 3**

## Which file is about what

| File | Topic |
|---|---|
| `AspNetCoreIdentity.Api/Program.cs` | Password rules and lockout settings |
| `AspNetCoreIdentity.Api/AppDbContext.cs` | The database context with the Identity tables |
| `AspNetCoreIdentity.Api/AccountEndpoints.cs` | Register, log in, second login step |
| `AspNetCoreIdentity.Api/TwoFactorEndpoints.cs` | Create the authenticator key and turn 2FA on |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `AspNetCoreIdentity.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `AspNetCoreIdentity.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then send the requests in `requests.http`. For the 2FA requests you need an authenticator app, such as Microsoft or Google Authenticator. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `AspNetCoreIdentity.Api/AppDbContext.cs` | IdentityDbContext brings the tables for users, roles, claims and tokens. |
| 2 | `AspNetCoreIdentity.Api/Program.cs` | Password rules and lockout: 3 wrong passwords close the account for 5 minutes. |
| 3 | `AspNetCoreIdentity.Api/AccountEndpoints.cs` | CreateAsync checks the rules and stores a hash, never the password. |
| 4 | `AspNetCoreIdentity.Api/AccountEndpoints.cs` | PasswordSignInAsync compares the hash, counts wrong attempts and knows about 2FA. |
| 5 | `AspNetCoreIdentity.Api/TwoFactorEndpoints.cs` | Create a secret key. The user adds it to an authenticator app on the phone. |
| 6 | `AspNetCoreIdentity.Api/TwoFactorEndpoints.cs` | Turn 2FA on only after one correct code, so nobody locks themselves out. |
| 7 | `AspNetCoreIdentity.Api/AccountEndpoints.cs` | Second step: the code from the phone. Wrong codes count for the lockout, too. |
