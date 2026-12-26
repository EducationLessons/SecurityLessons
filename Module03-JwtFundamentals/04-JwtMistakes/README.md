# 3.4 Common JWT mistakes

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/common-jwt-mistakes-alg-none-localstorage-and-long-lifetimes/565

Four typical mistakes: no signature check, localStorage, a token for a year, and your own login server. Three of them you attack yourself.

**Module 3: JWT Fundamentals, lesson 4**

## Which file is about what

| File | Topic |
|---|---|
| `JwtMistakes.Web/VulnerableEndpoints.cs` | The mistakes: no signature check, a token for JavaScript, a life of one year. Also the forged token |
| `JwtMistakes.Web/Program.cs` | The fixes: the JwtBearer handler, a short token in an HttpOnly cookie |
| `JwtMistakes.Web/Tokens.cs` | Creates real tokens and has the validation rules |
| `JwtMistakes.Web/wwwroot/index.html` | Shows what an attacker's script can read |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `JwtMistakes.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `JwtMistakes.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then send the requests in `requests.http`, and open https://localhost:7304 for the browser part. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `JwtMistakes.Web/VulnerableEndpoints.cs` | Mistake 1: the token is read, but the signature is never checked. |
| 2 | `JwtMistakes.Web/VulnerableEndpoints.cs` | The attack: anybody can write this token. "alg": "none" means "I have no signature". |
| 3 | `JwtMistakes.Web/Program.cs` | Fix for mistake 1: check the signature and allow only one algorithm. |
| 4 | `JwtMistakes.Web/VulnerableEndpoints.cs` | Mistakes 2 and 3: JavaScript gets the token to keep in localStorage, and it works for a whole year. |
| 5 | `JwtMistakes.Web/Program.cs` | The secure login: a short token in an HttpOnly cookie. The JavaScript code never sees it. |
| 6 | `JwtMistakes.Web/Program.cs` | Fix for mistake 2: the token comes from a cookie that JavaScript cannot read. |
| 7 | `JwtMistakes.Web/wwwroot/index.html` | A script from a bad package or an XSS bug runs with the same rights as your own code. |
