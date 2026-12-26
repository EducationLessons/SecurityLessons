# 6.2 OAuth flows: Authorization Code + PKCE, Client Credentials, Device Code

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/oauth-flows-by-hand-authorization-code-with-pkce-client-credentials-device-code/575

Three ways to get a token, written with plain HTTP calls so that you see every step.

**Module 6: OAuth 2.0 & OpenID Connect with Keycloak, lesson 2**

## Which file is about what

| File | Topic |
|---|---|
| `OAuthFlows.Web/AuthorizationCodeFlow.cs` | Login with a browser: state, PKCE, code, tokens |
| `OAuthFlows.Web/OtherFlows.cs` | Client credentials (a program) and device code (a TV) |
| `OAuthFlows.Web/Keycloak.cs` | One helper method that sends a form to Keycloak |
| `OAuthFlows.AppHost/AppHost.cs` | Starts Keycloak with the realm |
| `realm/shop-realm.json` | One client for each flow |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `OAuthFlows.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

Docker must be running, because Keycloak runs in a container.

```bash
aspire start
```

Then open http://localhost:5602/login (`ali` / `demo-password`), and send the requests in `requests.http` for the other two flows. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `OAuthFlows.AppHost/AppHost.cs` | Keycloak in a container. It starts with the realm from the "realm" folder. Admin console: http://localhost:8602 (admin / admin) |
| 2 | `OAuthFlows.Web/AuthorizationCodeFlow.cs` | Send the browser to Keycloak. The password is typed there, never in our app. |
| 3 | `OAuthFlows.Web/AuthorizationCodeFlow.cs` | Keycloak sends the browser back with a short-lived code. Exchange it for tokens, server to server. |
| 4 | `OAuthFlows.Web/OtherFlows.cs` | Client credentials: no user, no browser. The program logs in as itself. |
| 5 | `OAuthFlows.Web/OtherFlows.cs` | Device code, part 1: a TV asks for a code and shows it, together with an address, on its screen. |
| 6 | `OAuthFlows.Web/OtherFlows.cs` | Device code, part 2: the TV asks again and again, until the user has confirmed on the phone. |
