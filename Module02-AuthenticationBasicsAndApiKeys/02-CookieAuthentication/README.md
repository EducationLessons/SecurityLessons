# 2.2 Cookie authentication: HttpOnly, SameSite, 401/403 for API endpoints

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/cookie-authentication-in-aspnet-core-httponly-samesite-and-401-for-apis/558

A small web app with a login page, a protected page and a protected API endpoint. All three share one well-protected cookie.

**Module 2: Authentication Basics & API Key Auth, lesson 2**

## Which file is about what

| File | Topic |
|---|---|
| `CookieAuthentication.Web/Program.cs` | Cookie settings, lifetime, login path, the API endpoint |
| `CookieAuthentication.Web/Pages/Login.cshtml.cs` | Checks the password and writes the cookie |
| `CookieAuthentication.Web/Pages/Login.cshtml` | The login form |
| `CookieAuthentication.Web/Pages/Index.cshtml.cs` | A protected page and the logout |
| `CookieAuthentication.Web/Pages/Index.cshtml` | Shows that JavaScript cannot see the cookie |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `CookieAuthentication.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `CookieAuthentication.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then open https://localhost:7202 and log in with `ali` / `demo-password`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `CookieAuthentication.Web/Program.cs` | Protect the cookie itself. |
| 2 | `CookieAuthentication.Web/Program.cs` | Limit how long a login lives. An active user stays logged in. |
| 3 | `CookieAuthentication.Web/Program.cs` | Where a browser goes when a page needs a login. |
| 4 | `CookieAuthentication.Web/Pages/Login.cshtml.cs` | Check the password, then write the user into the encrypted cookie. |
| 5 | `CookieAuthentication.Web/Pages/Index.cshtml.cs` | A page that needs a login. Without one, the browser is redirected to /Login. |
| 6 | `CookieAuthentication.Web/Program.cs` | An API endpoint in the same app. Without a login it answers 401, not a redirect (since .NET 10). |
| 7 | `CookieAuthentication.Web/Pages/Index.cshtml.cs` | Logout deletes the cookie. |
