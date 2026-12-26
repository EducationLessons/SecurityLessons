# 6.6 Machine-to-machine with Client Credentials

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/machine-to-machine-access-with-oauth-client-credentials-in-net/579

A background job without a user gets its own token from Keycloak, keeps it, and calls a protected API.

**Module 6: OAuth 2.0 & OpenID Connect with Keycloak, lesson 6**

## Which file is about what

| File | Topic |
|---|---|
| `MachineToMachine.Job/ClientCredentialsTokens.cs` | Gets the token, keeps it, and adds it to each request |
| `MachineToMachine.Job/ReportJob.cs` | The program without a user: calls the API every 10 seconds |
| `MachineToMachine.Job/Program.cs` | Connects the HTTP client with the token handler |
| `MachineToMachine.Api/Program.cs` | Checks audience and scope, and shows who is calling |
| `MachineToMachine.AppHost/AppHost.cs` | Starts Keycloak and gives the secret to the job |
| `realm/shop-realm.json` | The client `report-job` with a service account |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `MachineToMachine.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

Docker must be running, because Keycloak runs in a container.

```bash
aspire start
```

Then open the Aspire dashboard and look at the console log of `job`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `MachineToMachine.AppHost/AppHost.cs` | Keycloak in a container. It starts with the realm from the "realm" folder. Admin console: http://localhost:8606 (admin / admin) |
| 2 | `MachineToMachine.Api/Program.cs` | The API checks the token as always. It asks for the scope, because there is no user and so no user role. |
| 3 | `MachineToMachine.Api/Program.cs` | "azp" (authorized party) is the client that asked for the token. |
| 4 | `MachineToMachine.Job/ClientCredentialsTokens.cs` | Gets a token with the client's own id and secret, and keeps it until shortly before it ends. |
| 5 | `MachineToMachine.Job/ClientCredentialsTokens.cs` | Adds the token to each outgoing request. |
| 6 | `MachineToMachine.Job/Program.cs` | Every request of this client gets a token. The job itself does not see it. |
| 7 | `MachineToMachine.Job/ReportJob.cs` | The program without a user: it runs every 10 seconds and calls the API. |
