# 2.1 Authentication schemes & handlers, multiple schemes

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/authentication-schemes-and-handlers-several-logins-in-one-api/557

One API that accepts a login cookie from people and Basic authentication from a partner system.

**Module 2: Authentication Basics & API Key Auth, lesson 1**

## Which file is about what

| File | Topic |
|---|---|
| `AuthenticationSchemes.Api/Program.cs` | Two schemes, the policy scheme that chooses between them, an endpoint that accepts only one |
| `AuthenticationSchemes.Api/BasicAuthenticationHandler.cs` | A handler written by hand: `NoResult`, `Fail`, `Success` |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `AuthenticationSchemes.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `AuthenticationSchemes.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `AuthenticationSchemes.Api/Program.cs` | A scheme is a name plus a handler. "Smart" is the default scheme: it only chooses one of the others. |
| 2 | `AuthenticationSchemes.Api/Program.cs` | Look at the request and forward it to the right scheme. |
| 3 | `AuthenticationSchemes.Api/BasicAuthenticationHandler.cs` | A handler answers one question: who sent this request? It has three possible answers. |
| 4 | `AuthenticationSchemes.Api/Program.cs` | People log in with a form and get a cookie. |
| 5 | `AuthenticationSchemes.Api/Program.cs` | Both schemes work here, because "Smart" picks one per request. |
| 6 | `AuthenticationSchemes.Api/Program.cs` | Only Basic works here. A cookie is not even read. |
