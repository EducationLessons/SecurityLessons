# 1.3 HTTPS enforcement, HSTS and Forwarded Headers behind a reverse proxy

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/https-hsts-and-forwarded-headers-behind-a-reverse-proxy/555

An API behind a small YARP proxy. The proxy ends TLS, and the API still knows that the client used HTTPS.

**Module 1: Security Fundamentals, lesson 3**

## Which file is about what

| File | Topic |
|---|---|
| `HttpsAndForwardedHeaders.Api/Program.cs` | HTTPS redirection, HSTS and `UseForwardedHeaders` |
| `HttpsAndForwardedHeaders.Proxy/Program.cs` | The reverse proxy that ends TLS and adds the `X-Forwarded-*` headers |
| `HttpsAndForwardedHeaders.AppHost/AppHost.cs` | Starts the API on HTTP and the proxy on HTTPS |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `HttpsAndForwardedHeaders.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `HttpsAndForwardedHeaders.AppHost/AppHost.cs` | The API speaks plain HTTP. Only the proxy talks to it. |
| 2 | `HttpsAndForwardedHeaders.AppHost/AppHost.cs` | The proxy is the public door: https://localhost:7123 and http://localhost:5123. |
| 3 | `HttpsAndForwardedHeaders.Proxy/Program.cs` | TLS ends here. YARP calls the API over HTTP and adds X-Forwarded-For, X-Forwarded-Proto and X-Forwarded-Host. |
| 4 | `HttpsAndForwardedHeaders.Api/Program.cs` | Which headers to read. By default they are accepted only from a proxy on the same machine. |
| 5 | `HttpsAndForwardedHeaders.Api/Program.cs` | Where HTTP requests are sent: the public HTTPS port, which belongs to the proxy. |
| 6 | `HttpsAndForwardedHeaders.Api/Program.cs` | HSTS: the browser uses only HTTPS for this site during the next 30 days. |
| 7 | `HttpsAndForwardedHeaders.Api/Program.cs` | Remember what the API sees before the forwarded headers are applied, to compare later. |
| 8 | `HttpsAndForwardedHeaders.Api/Program.cs` | First the real scheme and host, then every middleware that depends on them. |
| 9 | `HttpsAndForwardedHeaders.Api/Program.cs` | The proof: the same request, before and after UseForwardedHeaders. |
