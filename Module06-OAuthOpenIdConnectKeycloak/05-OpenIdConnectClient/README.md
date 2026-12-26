# 6.5 ASP.NET Core as OIDC client: login, logout, token refresh

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/openid-connect-login-logout-and-token-refresh-in-aspnet-core/578

A web app that logs in at Keycloak, calls an API, renews its tokens in the background and logs out completely.

**Module 6: OAuth 2.0 & OpenID Connect with Keycloak, lesson 5**

## Which file is about what

| File | Topic |
|---|---|
| `OpenIdConnectClient.Web/Program.cs` | Login, logout and the call to the API |
| `OpenIdConnectClient.Web/TokenRefresher.cs` | Gets a new access token shortly before the old one ends |
| `OpenIdConnectClient.Api/Program.cs` | The API that is called with the access token |
| `OpenIdConnectClient.AppHost/AppHost.cs` | Starts Keycloak with the realm |
| `realm/shop-realm.json` | Access tokens live only 30 seconds here, so that you can see the refresh |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `OpenIdConnectClient.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

Docker must be running, because Keycloak runs in a container.

```bash
aspire start
```

Then open https://localhost:7605 and log in as `ali` / `demo-password`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `OpenIdConnectClient.AppHost/AppHost.cs` | Keycloak in a container. It starts with the realm from the "realm" folder. Admin console: http://localhost:8605 (admin / admin) |
| 2 | `OpenIdConnectClient.Api/Program.cs` | A normal API with JwtBearer. It does not know the web app or its cookie. |
| 3 | `OpenIdConnectClient.Web/Program.cs` | Two schemes: the cookie remembers the user, OpenID Connect does the login. |
| 4 | `OpenIdConnectClient.Web/Program.cs` | Who we are, and where Keycloak is. PKCE and state are on by default. |
| 5 | `OpenIdConnectClient.Web/Program.cs` | Keep the tokens in the encrypted cookie. We need them to call the API, to refresh and to log out. |
| 6 | `OpenIdConnectClient.Web/Program.cs` | Login: send the browser to Keycloak, and come back to the start page. |
| 7 | `OpenIdConnectClient.Web/Program.cs` | Logout: delete our cookie AND end the session at Keycloak. |
| 8 | `OpenIdConnectClient.Web/Program.cs` | Call the API in the name of the user. |
| 9 | `OpenIdConnectClient.Web/TokenRefresher.cs` | Runs for every request with a cookie. If the access token is about to end, get a new one. |
| 10 | `OpenIdConnectClient.Web/TokenRefresher.cs` | Put the new tokens into the cookie and send the cookie again. |
