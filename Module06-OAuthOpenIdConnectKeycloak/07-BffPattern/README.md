# 6.7 BFF pattern for single-page apps

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/the-bff-pattern-for-single-page-apps-with-aspnet-core-and-yarp/580

A JavaScript page that shows private data without ever having a token. A small backend keeps the tokens and forwards the calls.

**Module 6: OAuth 2.0 & OpenID Connect with Keycloak, lesson 7**

## Which file is about what

| File | Topic |
|---|---|
| `BffPattern.Bff/Program.cs` | The BFF: login, logout, user info, and forwarding with the token |
| `BffPattern.Bff/wwwroot/app.js` | The JavaScript of the page: no token, only relative addresses |
| `BffPattern.Bff/wwwroot/index.html` | The page |
| `BffPattern.Api/Program.cs` | The API behind the BFF |
| `BffPattern.AppHost/AppHost.cs` | Starts Keycloak with the realm |
| `realm/shop-realm.json` | Users, clients and scopes |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `BffPattern.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

Docker must be running, because Keycloak runs in a container.

```bash
aspire start
```

Then open https://localhost:7607 and log in as `ali` / `demo-password`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `BffPattern.AppHost/AppHost.cs` | Keycloak in a container. It starts with the realm from the "realm" folder. Admin console: http://localhost:8607 (admin / admin) |
| 2 | `BffPattern.Api/Program.cs` | The API knows nothing about cookies or browsers. It accepts only access tokens. |
| 3 | `BffPattern.Bff/Program.cs` | The BFF does the login. The tokens stay on the server side, inside the encrypted HttpOnly cookie. |
| 4 | `BffPattern.Bff/Program.cs` | For the JavaScript endpoints: the cookie scheme answers 401 instead of starting a login. |
| 5 | `BffPattern.Bff/Program.cs` | Login and logout are normal links: the browser really leaves the page. |
| 6 | `BffPattern.Bff/Program.cs` | What the page may know about the user. No token in the answer. |
| 7 | `BffPattern.Bff/Program.cs` | Every call to /api needs our own header. Another site cannot send it without our permission (CORS). |
| 8 | `BffPattern.Bff/Program.cs` | Replace the cookie with the access token on the way to the API, and remove the prefix /api. |
| 9 | `BffPattern.Bff/wwwroot/app.js` | The browser code: relative addresses, our header, and no token anywhere. |
