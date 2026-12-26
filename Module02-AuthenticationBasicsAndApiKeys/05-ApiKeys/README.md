# 2.5 API keys: custom handler, hashing at rest, rotation & revocation

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/api-keys-in-aspnet-core-hashing-rotation-and-revocation/561

Create an API key, use it, replace it without downtime and switch it off. The server stores only a hash.

**Module 2: Authentication Basics & API Key Auth, lesson 5**

## Which file is about what

| File | Topic |
|---|---|
| `ApiKeys.Api/ApiKeyStore.cs` | Creates random keys and stores their hashes |
| `ApiKeys.Api/ApiKeyAuthenticationHandler.cs` | Turns the `X-Api-Key` header into a user |
| `ApiKeys.Api/Program.cs` | Registers the scheme and has the protected endpoint |
| `ApiKeys.Api/KeyManagementEndpoints.cs` | Create, list, rotate and revoke keys |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `ApiKeys.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `ApiKeys.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `ApiKeys.Api/ApiKeyStore.cs` | What the server keeps: a hash and some facts about the key, never the key itself. |
| 2 | `ApiKeys.Api/ApiKeyStore.cs` | The key has 32 random bytes. The caller sees it only this one time. |
| 3 | `ApiKeys.Api/ApiKeyStore.cs` | Hash the incoming key and look for the hash. |
| 4 | `ApiKeys.Api/ApiKeyAuthenticationHandler.cs` | Turns a valid X-Api-Key header into a user, so the rest of the app works as with any other login. |
| 5 | `ApiKeys.Api/Program.cs` | Register the handler like any other scheme. |
| 6 | `ApiKeys.Api/Program.cs` | The protected endpoint knows which client is calling. |
| 7 | `ApiKeys.Api/KeyManagementEndpoints.cs` | Create: the only response that has the key. |
| 8 | `ApiKeys.Api/KeyManagementEndpoints.cs` | What a thief would find in the database: hashes. |
| 9 | `ApiKeys.Api/KeyManagementEndpoints.cs` | Rotate: create a new key and let the old one live a little longer, so the client has time to switch. |
| 10 | `ApiKeys.Api/KeyManagementEndpoints.cs` | Revoke: the key stops working at once. |
