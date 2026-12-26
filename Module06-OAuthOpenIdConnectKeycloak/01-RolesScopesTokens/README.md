# 6.1 OAuth roles, scopes, ID token vs access token

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/oauth-roles-scopes-id-token-vs-access-token/574

Log in at Keycloak and see both tokens side by side. Then send the wrong one to the API.

**Module 6: OAuth 2.0 & OpenID Connect with Keycloak, lesson 1**

## Which file is about what

| File | Topic |
|---|---|
| `RolesScopesTokens.AppHost/AppHost.cs` | Starts Keycloak, the authorization server |
| `RolesScopesTokens.Web/Program.cs` | The client: asks for scopes, shows both tokens, calls the API |
| `RolesScopesTokens.Api/Program.cs` | The resource server: checks audience and scope |
| `realm/shop-realm.json` | The Keycloak realm with users, clients and the scope `orders.read` |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `RolesScopesTokens.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

Docker must be running, because Keycloak runs in a container.

```bash
aspire start
```

Then open https://localhost:7601 and log in as `ali` / `demo-password`. After that open https://localhost:7601/call-api. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `RolesScopesTokens.AppHost/AppHost.cs` | Keycloak in a container. It starts with the realm from the "realm" folder. Admin console: http://localhost:8601 (admin / admin) |
| 2 | `RolesScopesTokens.Web/Program.cs` | This app is the client. Keycloak is the authorization server. |
| 3 | `RolesScopesTokens.Web/Program.cs` | Scopes: what the app asks for. "openid" brings an ID token, "orders.read" opens the orders API. |
| 4 | `RolesScopesTokens.Web/Program.cs` | The two tokens side by side. |
| 5 | `RolesScopesTokens.Api/Program.cs` | This API is the resource server. It accepts only access tokens for "orders-api" with the scope "orders.read". |
| 6 | `RolesScopesTokens.Web/Program.cs` | Call the API twice: with the right token and with the wrong one. |
