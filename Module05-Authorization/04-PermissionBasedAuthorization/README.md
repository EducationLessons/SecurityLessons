# 5.4 Permission-based authorization

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/permission-based-authorization-in-aspnet-core/572

Endpoints ask for a permission, roles collect permissions, and an admin can change them while the app is running.

**Module 5: Authorization, lesson 4**

## Which file is about what

| File | Topic |
|---|---|
| `PermissionBasedAuthorization.Api/RolePermissions.cs` | The list of permissions, and which role has which of them |
| `PermissionBasedAuthorization.Api/RequirePermissionAttribute.cs` | An attribute that is a requirement at the same time |
| `PermissionBasedAuthorization.Api/PermissionHandler.cs` | Looks up the permissions of the user's roles |
| `PermissionBasedAuthorization.Api/Program.cs` | Endpoints that name a permission, and one that changes the permissions of a role |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `PermissionBasedAuthorization.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `PermissionBasedAuthorization.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `PermissionBasedAuthorization.Api/RolePermissions.cs` | All permissions of the app. The name says the thing and the action. |
| 2 | `PermissionBasedAuthorization.Api/RolePermissions.cs` | Which role has which permissions. In memory here; a table in a real app. |
| 3 | `PermissionBasedAuthorization.Api/RequirePermissionAttribute.cs` | An attribute that is also the requirement. No policy registration is needed for each permission. |
| 4 | `PermissionBasedAuthorization.Api/PermissionHandler.cs` | One handler for all permissions: look up what the roles of the user may do right now. |
| 5 | `PermissionBasedAuthorization.Api/Program.cs` | The endpoint says what it does. It does not know any role. |
| 6 | `PermissionBasedAuthorization.Api/Program.cs` | An admin changes the permissions of a role while the app is running. |
