# 7.2 Kestrel HTTPS configuration, certificate storage and rotation

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/kestrel-https-pfx-files-and-certificate-rotation-without-a-restart/582

Kestrel reads its certificate from a PFX file and takes a new one without a restart.

**Module 7: Certificates & TLS, lesson 2**

## Which file is about what

| File | Topic |
|---|---|
| `KestrelHttps.Api/CertificateStore.cs` | Loads the PFX file, watches it and writes a new one |
| `KestrelHttps.Api/Program.cs` | Connects Kestrel with the store and shows the TLS connection |
| `KestrelHttps.AppHost/AppHost.cs` | Creates the password of the PFX file as a secret parameter |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `KestrelHttps.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `KestrelHttps.Api/CertificateStore.cs` | A PFX file has the certificate and the private key, protected by a password. |
| 2 | `KestrelHttps.Api/Program.cs` | Kestrel asks for the certificate at each new connection. So a new one works without a restart. |
| 3 | `KestrelHttps.Api/CertificateStore.cs` | Something renews the file, for example a script or cert-manager. We only watch it. |
| 4 | `KestrelHttps.Api/CertificateStore.cs` | For the lesson we play the certificate authority ourselves and write a new self-signed certificate. |
| 5 | `KestrelHttps.Api/Program.cs` | Which TLS version did the client and the server agree on, and with which certificate? |
