# 2.4 Passkeys (WebAuthn) with ASP.NET Core Identity

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/passkeys-webauthn-with-aspnet-core-identity/560

Create an account and log in with a fingerprint, a face or a PIN. There is no password at all.

**Module 2: Authentication Basics & API Key Auth, lesson 4**

## Which file is about what

| File | Topic |
|---|---|
| `Passkeys.Web/Program.cs` | Identity with the passkey table, and the domain of the passkeys |
| `Passkeys.Web/PasskeyEndpoints.cs` | The server side: options and verification for registration and login |
| `Passkeys.Web/wwwroot/passkeys.js` | The browser side: talks to the device |
| `Passkeys.Web/wwwroot/index.html` | A page with three buttons |
| `Passkeys.Web/AppDbContext.cs` | The database context |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `Passkeys.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `Passkeys.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then open https://localhost:7204 in a browser. The user data is in `passkeys.db`; delete the file to start again. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `Passkeys.Web/Program.cs` | Schema version 3 adds the passkey table to ASP.NET Core Identity. |
| 2 | `Passkeys.Web/Program.cs` | A passkey belongs to one domain. A fake site with another domain cannot use it. |
| 3 | `Passkeys.Web/PasskeyEndpoints.cs` | Register, part 1: the server sends a random challenge and the user's name to the browser. |
| 4 | `Passkeys.Web/wwwroot/passkeys.js` | Register in the browser: the device creates a key pair and asks for a fingerprint, a face or a PIN. |
| 5 | `Passkeys.Web/PasskeyEndpoints.cs` | Register, part 2: check the signed answer and store the public key. |
| 6 | `Passkeys.Web/PasskeyEndpoints.cs` | Login, part 1: a new challenge. No user name is needed: the device knows which passkeys it has. |
| 7 | `Passkeys.Web/wwwroot/passkeys.js` | Log in: the device signs the challenge with the private key. The key never leaves the device. |
| 8 | `Passkeys.Web/PasskeyEndpoints.cs` | Login, part 2: check the signature with the stored public key and write the login cookie. |
