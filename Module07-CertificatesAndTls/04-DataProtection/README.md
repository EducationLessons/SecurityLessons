# 7.4 Data Protection API: purposes and a shared key ring

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/data-protection-in-aspnet-core-purposes-and-a-shared-key-ring/584

Three servers with the same app. Two share their keys and understand each other, the third one does not.

**Module 7: Certificates & TLS, lesson 4**

## Which file is about what

| File | Topic |
|---|---|
| `DataProtectionKeys.Api/Program.cs` | The key ring, purposes, and a link that works for a short time |
| `DataProtectionKeys.AppHost/AppHost.cs` | Starts the same app three times, with two key rings |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `DataProtectionKeys.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `DataProtectionKeys.AppHost/AppHost.cs` | The same app three times. Servers 1 and 2 share a key ring, server 3 has its own. |
| 2 | `DataProtectionKeys.Api/Program.cs` | The key ring: where the keys are, and which app they belong to. |
| 3 | `DataProtectionKeys.Api/Program.cs` | Protect and unprotect. The purpose is part of the key: a value for one purpose does not work for another one. |
| 4 | `DataProtectionKeys.Api/Program.cs` | A practical example: a link for a password reset that works for 10 seconds. |
