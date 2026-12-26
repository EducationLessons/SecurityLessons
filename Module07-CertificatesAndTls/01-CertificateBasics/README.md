# 7.1 X.509 certificates, the chain of trust and development certificates

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/x509-certificates-and-the-chain-of-trust-in-net/581

Create a small certificate authority in C#, sign four certificates and see which of them a browser would accept.

**Module 7: Certificates & TLS, lesson 1**

## Which file is about what

| File | Topic |
|---|---|
| `CertificateBasics.Api/CertificateFactory.cs` | Creates a root certificate and signs a certificate for a host name |
| `CertificateBasics.Api/Program.cs` | Shows the content of a certificate and checks chain, date and name |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `CertificateBasics.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `CertificateBasics.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `CertificateBasics.Api/CertificateFactory.cs` | The root: a certificate authority (CA). It signs itself, because nobody is above it. |
| 2 | `CertificateBasics.Api/CertificateFactory.cs` | A certificate for a website: the root signs it with the private key of the root. |
| 3 | `CertificateBasics.Api/Program.cs` | Our own small world: one root that we trust, one that we do not, and four certificates. |
| 4 | `CertificateBasics.Api/Program.cs` | What is inside a certificate? |
| 5 | `CertificateBasics.Api/Program.cs` | The three questions of a browser: is the chain good, is the date good, is it the right name? |
