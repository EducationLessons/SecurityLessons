# 5.1 Role-, claims- and policy-based authorization

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/role-claims-and-policy-based-authorization-in-aspnet-core/569

Four users and four endpoints that show when a role is enough, when you need a claim, and when you need a policy.

**Module 5: Authorization, lesson 1**

## Which file is about what

| File | Topic |
|---|---|
| `RolesClaimsPolicies.Api/Program.cs` | A role rule, a claim rule and two named policies |
| `RolesClaimsPolicies.Api/DemoLogin.cs` | Four demo users with roles and departments |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `RolesClaimsPolicies.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `RolesClaimsPolicies.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `RolesClaimsPolicies.Api/DemoLogin.cs` | Four users with different roles and departments. A role is a claim, too. |
| 2 | `RolesClaimsPolicies.Api/Program.cs` | A policy is a rule with a name. All conditions inside must be true. |
| 3 | `RolesClaimsPolicies.Api/Program.cs` | Role: which group does the user belong to? One of the listed roles is enough. |
| 4 | `RolesClaimsPolicies.Api/Program.cs` | Claim: one fact about the user. Name and value must match. |
| 5 | `RolesClaimsPolicies.Api/Program.cs` | Policy: the endpoint names the rule, and the rule lives in one place. |
