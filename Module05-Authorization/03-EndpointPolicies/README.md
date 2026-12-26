# 5.3 Endpoint-level policies and secure by default

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/endpoint-policies-and-setfallbackpolicy-secure-by-default/571

Rules for one endpoint, for a group, and a fallback policy that protects the endpoint somebody forgot.

**Module 5: Authorization, lesson 3**

## Which file is about what

| File | Topic |
|---|---|
| `EndpointPolicies.Api/Program.cs` | Fallback policy, public endpoints, group rules, and the `AllowAnonymous` trap |
| `EndpointPolicies.ServiceDefaults/Extensions.cs` | The health checks are open with `AllowAnonymous`, because the fallback policy would block them |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `EndpointPolicies.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `EndpointPolicies.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `EndpointPolicies.Api/Program.cs` | The safety net: an endpoint without any rule needs at least a login. |
| 2 | `EndpointPolicies.Api/Program.cs` | Public endpoints must say so. |
| 3 | `EndpointPolicies.Api/Program.cs` | Somebody forgot the authorization here. The fallback policy protects the endpoint anyway. |
| 4 | `EndpointPolicies.Api/Program.cs` | One rule for the whole group. |
| 5 | `EndpointPolicies.Api/Program.cs` | Rules add up: this endpoint needs "Admin" from the group AND "CanDelete". |
| 6 | `EndpointPolicies.Api/Program.cs` | Be careful: AllowAnonymous wins against every rule of the group. |
