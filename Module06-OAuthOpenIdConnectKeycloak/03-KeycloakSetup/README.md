# 6.3 Keycloak setup: realms, clients, users, roles, client scopes and mappers

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/keycloak-setup-with-c-realms-clients-roles-client-scopes-and-mappers/576

Start with an empty Keycloak and build a realm step by step from C#. Then look into a token to see what each step did.

**Module 6: OAuth 2.0 & OpenID Connect with Keycloak, lesson 3**

## Which file is about what

| File | Topic |
|---|---|
| `KeycloakSetup.Setup/ShopRealm.cs` | The setup itself: realm, roles, user, client scope with mapper, client |
| `KeycloakSetup.Setup/KeycloakAdmin.cs` | A thin client for the Keycloak Admin REST API |
| `KeycloakSetup.Setup/Program.cs` | `POST /setup`, and an endpoint that shows the claims of a token |
| `KeycloakSetup.AppHost/AppHost.cs` | Starts an empty Keycloak |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `KeycloakSetup.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

Docker must be running, because Keycloak runs in a container.

```bash
aspire start
```

Then send the requests in `requests.http`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `KeycloakSetup.AppHost/AppHost.cs` | An empty Keycloak. Admin console: http://localhost:8603 (admin / admin) |
| 2 | `KeycloakSetup.Setup/KeycloakAdmin.cs` | A thin client for the Keycloak Admin REST API. It logs in as the admin of the container. |
| 3 | `KeycloakSetup.Setup/ShopRealm.cs` | Realm: a closed world with its own users, clients and keys. Never use the realm "master" for your app. |
| 4 | `KeycloakSetup.Setup/ShopRealm.cs` | Roles: groups of users in this realm. |
| 5 | `KeycloakSetup.Setup/ShopRealm.cs` | A user with a password and a role. |
| 6 | `KeycloakSetup.Setup/ShopRealm.cs` | Client scope with a mapper: whoever gets the scope "orders.read" also gets "orders-api" as audience. |
| 7 | `KeycloakSetup.Setup/ShopRealm.cs` | Client: an app that may ask for tokens. Here: a web app with login, a secret and one allowed return address. |
| 8 | `KeycloakSetup.Setup/ShopRealm.cs` | Allow the client to ask for the scope. Optional: it gets the scope only when it asks. |
| 9 | `KeycloakSetup.Setup/Program.cs` | The proof: get a token for ali and look inside. Try it with and without the scope. |
