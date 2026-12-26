# 9.4 CORS configuration

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/cors-in-aspnet-core-what-it-allows-and-what-it-does-not-protect/591

A page on one port calls an API on another one. You see what the browser blocks, what it allows and what CORS does not do.

**Module 9: Web Vulnerabilities & Hardening, lesson 4**

## Which file is about what

| File | Topic |
|---|---|
| `CorsDemo.Api/Program.cs` | Three policies: public, our frontend, and one that you must not copy |
| `CorsDemo.Web/wwwroot/index.html` | A page from another origin that calls the API |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `CorsDemo.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `CorsDemo.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then open http://localhost:5924 and press the buttons. Keep the console of the browser open. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `CorsDemo.Api/Program.cs` | Public data without a login: every website may read it. |
| 2 | `CorsDemo.Api/Program.cs` | Our own frontend: exactly this origin, these methods and these headers. Cookies are allowed. |
| 3 | `CorsDemo.Api/Program.cs` | Do not copy this: every website may send requests with the user's cookie and read the answer. |
| 4 | `CorsDemo.Api/Program.cs` | No policy: the browser does not give the answer to a script from another origin. |
| 5 | `CorsDemo.Web/wwwroot/index.html` | The browser asks another origin. If the API does not allow it, fetch fails with a TypeError. |
| 6 | `CorsDemo.Web/wwwroot/index.html` | PUT with JSON and DELETE: the browser first asks for permission with an OPTIONS request (preflight). |
