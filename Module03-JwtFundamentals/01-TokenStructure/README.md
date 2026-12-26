# 3.1 JWT structure and claims

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/jwt-structure-and-claims-what-is-inside-a-token/562

Create a token, read it without a key, change it, and see that the signature notices.

**Module 3: JWT Fundamentals, lesson 1**

## Which file is about what

| File | Topic |
|---|---|
| `TokenStructure.Api/Program.cs` | Four endpoints: create, read, check and tamper with a token |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `TokenStructure.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `TokenStructure.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `TokenStructure.Api/Program.cs` | The secret key of this lesson: random, and new on every start. |
| 2 | `TokenStructure.Api/Program.cs` | Create a token: standard claims, your own claims, and a signature. |
| 3 | `TokenStructure.Api/Program.cs` | Read a token without any key: the first two parts are only Base64Url text. |
| 4 | `TokenStructure.Api/Program.cs` | Check a token: only the key can tell whether somebody changed it. |
| 5 | `TokenStructure.Api/Program.cs` | An attacker changes the role and keeps the old signature. |
