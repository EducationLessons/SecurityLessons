# 4.2 JWKS endpoint and kid-based key rotation

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/jwks-endpoint-and-jwt-key-rotation-with-kid/567

A login server that publishes its public keys, and an API that finds the right key by itself, also after a change.

**Module 4: JWT Signing: Symmetric vs Asymmetric, lesson 2**

## Which file is about what

| File | Topic |
|---|---|
| `KeyRotation.Auth/KeyRing.cs` | The published keys and the three phases of a rotation |
| `KeyRotation.Auth/Program.cs` | Discovery document, JWKS endpoint, token endpoint |
| `KeyRotation.Api/Program.cs` | The API: an `Authority` instead of a key |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `KeyRotation.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `KeyRotation.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `KeyRotation.Auth/KeyRing.cs` | All keys that the login server publishes. One of them signs new tokens. |
| 2 | `KeyRotation.Auth/KeyRing.cs` | Rotation, phase 1: publish a new key, but do not sign with it yet. The APIs need time to download it. |
| 3 | `KeyRotation.Auth/KeyRing.cs` | The kid (key id) tells the API which key belongs to a token. |
| 4 | `KeyRotation.Auth/Program.cs` | The discovery document: the API starts here and finds the address of the keys. |
| 5 | `KeyRotation.Auth/Program.cs` | JWKS, the JSON Web Key Set: the public part of every key, each with its kid. |
| 6 | `KeyRotation.Auth/Program.cs` | Sign with the current key. Its kid goes into the token header by itself. |
| 7 | `KeyRotation.Auth/Program.cs` | For the demo anybody can call these. In real life a timer or an administrator does it. |
| 8 | `KeyRotation.Api/Program.cs` | No key in this project. The handler downloads the keys from the login server and remembers them. |
| 9 | `KeyRotation.Api/Program.cs` | An unknown kid makes the handler download the keys again, at most once in this time (default: 5 minutes). |
