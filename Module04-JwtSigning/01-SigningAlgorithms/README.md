# 4.1 HS256 vs RS256 / ES256, key generation and storage

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/hs256-vs-rs256-vs-es256-choosing-a-jwt-signing-algorithm-in-net/566

A login server signs with three algorithms. Then you look at what a hacked API could do with the key it has.

**Module 4: JWT Signing: Symmetric vs Asymmetric, lesson 1**

## Which file is about what

| File | Topic |
|---|---|
| `SigningAlgorithms.Api/KeyStore.cs` | Creates, stores and loads the keys; hands out the public half |
| `SigningAlgorithms.Api/Program.cs` | The login server signs, the orders API verifies |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `SigningAlgorithms.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `SigningAlgorithms.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `SigningAlgorithms.Api/KeyStore.cs` | Creates the keys on the first start and keeps them in the "keys" folder. Git ignores this folder. |
| 2 | `SigningAlgorithms.Api/KeyStore.cs` | HS256: one secret. The same 32 bytes sign and verify. |
| 3 | `SigningAlgorithms.Api/KeyStore.cs` | RS256 and ES256: a key pair. This is the private half, and only the login server may have it. |
| 4 | `SigningAlgorithms.Api/KeyStore.cs` | The public half. Everybody may see it: it can verify, but not sign. |
| 5 | `SigningAlgorithms.Api/Program.cs` | The login server signs. It uses the secret (HS256) or the private key (RS256, ES256). |
| 6 | `SigningAlgorithms.Api/Program.cs` | The orders API verifies. It has the same secret (HS256) or only the public key (RS256, ES256). |
| 7 | `SigningAlgorithms.Api/Program.cs` | Somebody has broken into the orders API. Can they create tokens with the key they find there? |
