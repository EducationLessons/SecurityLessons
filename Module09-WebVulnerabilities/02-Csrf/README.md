# 9.2 CSRF: automatic protection in .NET 11 and antiforgery tokens

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/csrf-in-net-11-automatic-protection-and-its-gaps/589

An evil website tries to send money from your account. .NET 11 stops it, except in two cases that you should know.

**Module 9: Web Vulnerabilities & Hardening, lesson 2**

## Which file is about what

| File | Topic |
|---|---|
| `Csrf.Shop/Program.cs` | The endpoints: protected, switched off, forgotten and fixed |
| `Csrf.Shop/SameOriginExtensions.cs` | Protection for endpoints that read no form |
| `Csrf.Shop/Pages/TokenForm.cshtml` | A Razor Pages form with a hidden token |
| `Csrf.Shop/Pages/TokenForm.cshtml.cs` | Razor Pages check the token by themselves |
| `Csrf.Shop/Pages/Index.cshtml` | The start page with the normal form |
| `Csrf.Shop/Bank.cs` | The account that the attacker wants |
| `Csrf.EvilSite/wwwroot/index.html` | The attack: hidden forms that go to the shop |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `Csrf.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `Csrf.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then open http://localhost:5902 and log in. In the same browser open the evil site http://localhost:5922 and press the buttons. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `Csrf.Shop/Program.cs` | The login writes a cookie. From now on the browser sends it with every request to this site. |
| 2 | `Csrf.EvilSite/wwwroot/index.html` | The attack: hidden forms that go to the shop. The browser adds the shop's cookie by itself. |
| 3 | `Csrf.Shop/Program.cs` | Protected by .NET 11 without any code: an endpoint that reads a form refuses requests from other origins. |
| 4 | `Csrf.Shop/Program.cs` | The same endpoint with the protection switched off. This is how it was without antiforgery. |
| 5 | `Csrf.Shop/Program.cs` | A trap: this endpoint reads no form, so nobody asks for the result of the check. |
| 6 | `Csrf.Shop/Program.cs` | The fix: ask for the check, and look at its result. |
| 7 | `Csrf.Shop/SameOriginExtensions.cs` | The attribute makes the middleware check the request. The filter refuses it when the check has failed. |
| 8 | `Csrf.Shop/Pages/TokenForm.cshtml` | Razor adds a hidden field with a secret token to every form with method="post". |
| 9 | `Csrf.Shop/Pages/TokenForm.cshtml.cs` | Razor Pages check the token by themselves before OnPost runs. A missing or wrong token gives 400. |
