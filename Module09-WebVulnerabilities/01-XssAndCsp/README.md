# 9.1 XSS, Content Security Policy and security headers

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/xss-and-content-security-policy-in-aspnet-core/588

One malicious comment on three pages: it runs, it is shown as text, and it is stopped by the browser.

**Module 9: Web Vulnerabilities & Hardening, lesson 1**

## Which file is about what

| File | Topic |
|---|---|
| `XssAndCsp.Web/Guestbook.cs` | The comments, one of them from an attacker |
| `XssAndCsp.Web/Pages/Vulnerable.cshtml` | The bug: `Html.Raw` |
| `XssAndCsp.Web/Pages/Secure.cshtml` | The fix: a normal `@` |
| `XssAndCsp.Web/Pages/WithCsp.cshtml` | The bug again, but stopped by a content security policy |
| `XssAndCsp.Web/SecurityHeaders.cs` | CSP with a nonce, and three more headers |
| `XssAndCsp.Web/Program.cs` | Adds the headers to every page except the vulnerable one |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `XssAndCsp.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `XssAndCsp.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then open http://localhost:5901/vulnerable, `/secure` and `/with-csp` in the browser. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `XssAndCsp.Web/Guestbook.cs` | What an attacker typed into the comment field. The browser cannot load the image and runs "onerror". |
| 2 | `XssAndCsp.Web/Pages/Vulnerable.cshtml` | The bug: Html.Raw writes the comment as HTML. |
| 3 | `XssAndCsp.Web/Pages/Secure.cshtml` | The fix: a normal @ writes the comment as text. |
| 4 | `XssAndCsp.Web/SecurityHeaders.cs` | A new random value for each response. Only scripts that carry it may run. |
| 5 | `XssAndCsp.Web/SecurityHeaders.cs` | Three more headers that cost nothing. |
| 6 | `XssAndCsp.Web/Pages/WithCsp.cshtml` | The bug is still here, but the browser refuses to run the attacker's code. |
