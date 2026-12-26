# 6.4 JwtBearer against Keycloak, role mapping with IClaimsTransformation

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/jwtbearer-with-keycloak-map-realm-roles-with-iclaimstransformation/577

An API that trusts Keycloak with three lines, and a small class that makes Keycloak roles work with `RequireRole`.

**Module 6: OAuth 2.0 & OpenID Connect with Keycloak, lesson 4**

## Which file is about what

| File | Topic |
|---|---|
| `JwtBearerWithKeycloak.Api/Program.cs` | `AddJwtBearer` with the realm as `Authority`, and two protected endpoints |
| `JwtBearerWithKeycloak.Api/KeycloakRolesTransformation.cs` | Turns the JSON claim `realm_access` into role claims |
| `JwtBearerWithKeycloak.AppHost/AppHost.cs` | Starts Keycloak with the realm |
| `realm/shop-realm.json` | Users `ali` (customer) and `ayse` (admin), and a client for tests |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `JwtBearerWithKeycloak.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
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
| 1 | `JwtBearerWithKeycloak.AppHost/AppHost.cs` | Keycloak in a container. It starts with the realm from the "realm" folder. Admin console: http://localhost:8604 (admin / admin) |
| 2 | `JwtBearerWithKeycloak.Api/Program.cs` | The realm address is all the API needs: keys and issuer come from the discovery document. |
| 3 | `JwtBearerWithKeycloak.Api/Program.cs` | Keep the claim names of Keycloak and show the user name as Identity.Name. |
| 4 | `JwtBearerWithKeycloak.Api/KeycloakRolesTransformation.cs` | Keycloak puts the roles into one JSON claim: "realm_access": { "roles": [ "admin", ... ] }. |
| 5 | `JwtBearerWithKeycloak.Api/Program.cs` | Runs after the token was checked and before authorization. |
| 6 | `JwtBearerWithKeycloak.Api/Program.cs` | Shows the original claim and the new ones. |
