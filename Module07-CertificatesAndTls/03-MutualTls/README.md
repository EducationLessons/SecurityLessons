# 7.3 Mutual TLS and client-certificate authentication

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/mutual-tls-and-client-certificate-authentication-in-aspnet-core/583

The API checks the certificate of the caller. A known partner gets in, a stranger and a caller without a certificate do not.

**Module 7: Certificates & TLS, lesson 3**

## Which file is about what

| File | Topic |
|---|---|
| `MutualTls.Certificates/Program.cs` | Runs first: creates two CAs and two client certificates |
| `MutualTls.Api/Program.cs` | Asks for a client certificate and checks it with `AddCertificate` |
| `MutualTls.Client/Program.cs` | Calls the API with a good, a foreign and no certificate |
| `MutualTls.AppHost/AppHost.cs` | Starts the three projects in the right order |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `MutualTls.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

The client must trust the development certificate of the API: `dotnet dev-certs https --trust`.

```bash
aspire start
```

Then send the requests in `requests.http`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `MutualTls.Certificates/Program.cs` | Runs once before the other projects and writes the certificates into the folder "certs". |
| 2 | `MutualTls.Certificates/Program.cs` | One certificate for the partner "acme", and one from a CA that the API does not know. |
| 3 | `MutualTls.Api/Program.cs` | TLS level: ask every client for a certificate. AllowCertificate also lets clients without one connect. |
| 4 | `MutualTls.Api/Program.cs` | Application level: accept only certificates that our partner CA has signed. |
| 5 | `MutualTls.Api/Program.cs` | The certificate is real. Now decide who it is, and whether we know this partner. |
| 6 | `MutualTls.Client/Program.cs` | One HttpClient for each certificate, and one without. |
| 7 | `MutualTls.Client/Program.cs` | Call the API as "acme", as "mallory" or with no certificate at all. |
