# 1.4 Secrets management & vulnerable NuGet package scanning

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/secrets-management-and-vulnerable-nuget-package-scanning-in-net/556

One API with two secrets. One comes from user secrets, one from an Aspire parameter, and none from the repository.

**Module 1: Security Fundamentals, lesson 4**

## Which file is about what

| File | Topic |
|---|---|
| `SecretsManagement.Api/SecretOptions.cs` | The list of secrets the app needs, all required |
| `SecretsManagement.Api/appsettings.json` | Shows the names of the secrets with empty values |
| `SecretsManagement.Api/Program.cs` | Validation at startup, the Key Vault switch, the endpoint that shows the source of each secret |
| `SecretsManagement.Api/SecretsManagement.Api.csproj` | `UserSecretsId`, and the NuGet audit settings that stop the build |
| `SecretsManagement.AppHost/AppHost.cs` | Creates a secret parameter and passes it as an environment variable |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `SecretsManagement.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

Set the first secret once, from the lesson folder: `dotnet user-secrets set "Secrets:PaymentApiKey" "demo-key-1234567890" --project SecretsManagement.Api`

```bash
aspire start
```

Then send the requests in `requests.http`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `SecretsManagement.Api/SecretOptions.cs` | The secrets this app needs. appsettings.json has the names with empty values, never the real ones. |
| 2 | `SecretsManagement.Api/SecretsManagement.Api.csproj` | The name of the user secrets folder of this project, outside the repository. |
| 3 | `SecretsManagement.Api/Program.cs` | Stop at startup when a secret is missing, not at the first customer request. |
| 4 | `SecretsManagement.AppHost/AppHost.cs` | A secret parameter. Aspire creates a random value here; the dashboard shows it masked. |
| 5 | `SecretsManagement.AppHost/AppHost.cs` | The API receives it as an environment variable. Two underscores mean one configuration level. |
| 6 | `SecretsManagement.Api/Program.cs` | Production: Azure Key Vault. Off in this lesson, because KeyVault:Uri is empty. |
| 7 | `SecretsManagement.Api/Program.cs` | Shows where each secret comes from. It never returns the value itself. |
| 8 | `SecretsManagement.Api/SecretsManagement.Api.csproj` | Check indirect packages too, and stop the build when a package has a high or critical vulnerability. |
