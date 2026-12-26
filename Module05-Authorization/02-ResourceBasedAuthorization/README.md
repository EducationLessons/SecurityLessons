# 5.2 Requirements, handlers and resource-based authorization

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/resource-based-authorization-requirements-and-handlers-in-aspnet-core/570

Write your own rule, then a rule that depends on the document: only the owner or an editor may change it.

**Module 5: Authorization, lesson 2**

## Which file is about what

| File | Topic |
|---|---|
| `ResourceBasedAuthorization.Api/MinimumAge.cs` | A requirement and a handler that look only at the user |
| `ResourceBasedAuthorization.Api/EditDocument.cs` | A requirement with two handlers that also look at the document |
| `ResourceBasedAuthorization.Api/Program.cs` | Registration, and the call of `IAuthorizationService` inside an endpoint |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `ResourceBasedAuthorization.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `ResourceBasedAuthorization.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `ResourceBasedAuthorization.Api/MinimumAge.cs` | A requirement is only data: what do we ask for? |
| 2 | `ResourceBasedAuthorization.Api/MinimumAge.cs` | A handler is the code that checks it. |
| 3 | `ResourceBasedAuthorization.Api/EditDocument.cs` | This handler also gets the document, so it can compare the owner with the user. |
| 4 | `ResourceBasedAuthorization.Api/EditDocument.cs` | A second handler for the same requirement. One success is enough: owner OR editor. |
| 5 | `ResourceBasedAuthorization.Api/Program.cs` | Connect names, requirements and handlers. |
| 6 | `ResourceBasedAuthorization.Api/Program.cs` | The rule needs only the user, so the endpoint can name it. |
| 7 | `ResourceBasedAuthorization.Api/Program.cs` | The rule needs the document. Load it first, then ask IAuthorizationService. |
