# ASP.NET Core Security

.NET 11 and Aspire samples. Every module is a folder and every topic is a folder inside it, with its own code, `requests.http` and article.

Requirements: .NET 11 SDK and the Aspire CLI.

Each lesson folder has a `README.md` that says which file is about which topic, and in which order to read the code.

## Module 1: Security Fundamentals

| Lesson | Folder | Main files |
|---|---|---|
| 1.1 OWASP Top 10 & OWASP API Security Top 10 | [01-OwaspTop10](Module01-SecurityFundamentals/01-OwaspTop10) | `VulnerableEndpoints.cs`, `SecureEndpoints.cs` |
| 1.2 Security pipeline: middleware order, ClaimsPrincipal, HttpContext.User | [02-SecurityPipeline](Module01-SecurityFundamentals/02-SecurityPipeline) | `Program.cs`, `MembersOnlyExtensions.cs` |
| 1.3 HTTPS enforcement, HSTS and Forwarded Headers behind a reverse proxy | [03-HttpsAndForwardedHeaders](Module01-SecurityFundamentals/03-HttpsAndForwardedHeaders) | `Api/Program.cs`, `Proxy/Program.cs` |
| 1.4 Secrets management & vulnerable NuGet package scanning | [04-SecretsManagement](Module01-SecurityFundamentals/04-SecretsManagement) | `Program.cs`, `SecretOptions.cs`, `SecretsManagement.Api.csproj` |

## Module 2: Authentication Basics & API Key Auth

| Lesson | Folder | Main files |
|---|---|---|
| 2.1 Authentication schemes & handlers, multiple schemes | [01-AuthenticationSchemes](Module02-AuthenticationBasicsAndApiKeys/01-AuthenticationSchemes) | `Program.cs`, `BasicAuthenticationHandler.cs` |
| 2.2 Cookie authentication: HttpOnly, SameSite, 401/403 for API endpoints | [02-CookieAuthentication](Module02-AuthenticationBasicsAndApiKeys/02-CookieAuthentication) | `Program.cs`, `Pages/Login.cshtml.cs` |
| 2.3 ASP.NET Core Identity: password hashing, lockout, 2FA | [03-AspNetCoreIdentity](Module02-AuthenticationBasicsAndApiKeys/03-AspNetCoreIdentity) | `AccountEndpoints.cs`, `TwoFactorEndpoints.cs`, `Program.cs` |
| 2.4 Passkeys (WebAuthn) with ASP.NET Core Identity | [04-Passkeys](Module02-AuthenticationBasicsAndApiKeys/04-Passkeys) | `PasskeyEndpoints.cs`, `wwwroot/passkeys.js` |
| 2.5 API keys: custom handler, hashing at rest, rotation & revocation | [05-ApiKeys](Module02-AuthenticationBasicsAndApiKeys/05-ApiKeys) | `ApiKeyStore.cs`, `ApiKeyAuthenticationHandler.cs`, `KeyManagementEndpoints.cs` |

## Module 3: JWT Fundamentals

| Lesson | Folder | Main files |
|---|---|---|
| 3.1 JWT structure and claims | [01-TokenStructure](Module03-JwtFundamentals/01-TokenStructure) | `Program.cs` |
| 3.2 JwtBearer setup and TokenValidationParameters | [02-JwtBearerValidation](Module03-JwtFundamentals/02-JwtBearerValidation) | `Program.cs`, `TokenFactory.cs` |
| 3.3 Access tokens, refresh tokens and revocation | [03-RefreshTokens](Module03-JwtFundamentals/03-RefreshTokens) | `RefreshTokenStore.cs`, `AccessTokens.cs`, `Program.cs` |
| 3.4 Common JWT mistakes | [04-JwtMistakes](Module03-JwtFundamentals/04-JwtMistakes) | `VulnerableEndpoints.cs`, `Program.cs`, `wwwroot/index.html` |

## Module 4: JWT Signing: Symmetric vs Asymmetric

| Lesson | Folder | Main files |
|---|---|---|
| 4.1 HS256 vs RS256 / ES256, key generation and storage | [01-SigningAlgorithms](Module04-JwtSigning/01-SigningAlgorithms) | `KeyStore.cs`, `Program.cs` |
| 4.2 JWKS endpoint and kid-based key rotation | [02-JwksAndKeyRotation](Module04-JwtSigning/02-JwksAndKeyRotation) | `KeyRing.cs`, `Auth/Program.cs`, `Api/Program.cs` |
| 4.3 Hands-on: issue, validate and break tokens | [03-BreakingTokens](Module04-JwtSigning/03-BreakingTokens) | `TokenLab.cs`, `Program.cs` |

## Module 5: Authorization

| Lesson | Folder | Main files |
|---|---|---|
| 5.1 Role-, claims- and policy-based authorization | [01-RolesClaimsPolicies](Module05-Authorization/01-RolesClaimsPolicies) | `Program.cs`, `DemoLogin.cs` |
| 5.2 Requirements, handlers and resource-based authorization | [02-ResourceBasedAuthorization](Module05-Authorization/02-ResourceBasedAuthorization) | `MinimumAge.cs`, `EditDocument.cs`, `Program.cs` |
| 5.3 Endpoint-level policies and secure by default | [03-EndpointPolicies](Module05-Authorization/03-EndpointPolicies) | `Program.cs` |
| 5.4 Permission-based authorization | [04-PermissionBasedAuthorization](Module05-Authorization/04-PermissionBasedAuthorization) | `RequirePermissionAttribute.cs`, `PermissionHandler.cs`, `RolePermissions.cs` |
| 5.5 Testing authorization with WebApplicationFactory | [05-TestingAuthorization](Module05-Authorization/05-TestingAuthorization) | `AuthorizationTests.cs`, `ApiFactory.cs`, `TestUserHandler.cs` |

## Module 6: OAuth 2.0 & OpenID Connect with Keycloak

| Lesson | Folder | Main files |
|---|---|---|
| 6.1 OAuth roles, scopes, ID token vs access token | [01-RolesScopesTokens](Module06-OAuthOpenIdConnectKeycloak/01-RolesScopesTokens) | `Web/Program.cs`, `Api/Program.cs` |
| 6.2 OAuth flows: Authorization Code + PKCE, Client Credentials, Device Code | [02-OAuthFlows](Module06-OAuthOpenIdConnectKeycloak/02-OAuthFlows) | `AuthorizationCodeFlow.cs`, `OtherFlows.cs` |
| 6.3 Keycloak setup: realms, clients, users, roles, client scopes and mappers | [03-KeycloakSetup](Module06-OAuthOpenIdConnectKeycloak/03-KeycloakSetup) | `ShopRealm.cs`, `Program.cs` |
| 6.4 JwtBearer against Keycloak, role mapping with IClaimsTransformation | [04-JwtBearerWithKeycloak](Module06-OAuthOpenIdConnectKeycloak/04-JwtBearerWithKeycloak) | `Program.cs`, `KeycloakRolesTransformation.cs` |
| 6.5 ASP.NET Core as OIDC client: login, logout, token refresh | [05-OpenIdConnectClient](Module06-OAuthOpenIdConnectKeycloak/05-OpenIdConnectClient) | `Web/Program.cs`, `TokenRefresher.cs` |
| 6.6 Machine-to-machine with Client Credentials | [06-MachineToMachine](Module06-OAuthOpenIdConnectKeycloak/06-MachineToMachine) | `ClientCredentialsTokens.cs`, `ReportJob.cs`, `Api/Program.cs` |
| 6.7 BFF pattern for single-page apps | [07-BffPattern](Module06-OAuthOpenIdConnectKeycloak/07-BffPattern) | `Bff/Program.cs`, `wwwroot/app.js` |

## Module 7: Certificates & TLS

| Lesson | Folder | Main files |
|---|---|---|
| 7.1 X.509 certificates, the chain of trust and development certificates | [01-CertificateBasics](Module07-CertificatesAndTls/01-CertificateBasics) | `CertificateFactory.cs`, `Program.cs` |
| 7.2 Kestrel HTTPS configuration, certificate storage and rotation | [02-KestrelHttps](Module07-CertificatesAndTls/02-KestrelHttps) | `CertificateStore.cs`, `Program.cs` |
| 7.3 Mutual TLS and client-certificate authentication | [03-MutualTls](Module07-CertificatesAndTls/03-MutualTls) | `Api/Program.cs`, `Client/Program.cs`, `Certificates/Program.cs` |
| 7.4 Data Protection API: purposes and a shared key ring | [04-DataProtection](Module07-CertificatesAndTls/04-DataProtection) | `Api/Program.cs`, `AppHost.cs` |

## Module 8: Rate Limiting & Throttling

| Lesson | Folder | Main files |
|---|---|---|
| 8.1 Rate limiting middleware: four algorithms, 429 and Retry-After | [01-RateLimitingAlgorithms](Module08-RateLimiting/01-RateLimitingAlgorithms) | `Api/Program.cs`, `Client/Program.cs` |
| 8.2 Partitioning rate limits by IP address, user and API key | [02-Partitioning](Module08-RateLimiting/02-Partitioning) | `Program.cs`, `ApiKeyHandler.cs` |
| 8.3 Rate limits for several instances: Redis and gateway | [03-DistributedRateLimiting](Module08-RateLimiting/03-DistributedRateLimiting) | `RedisFixedWindow.cs`, `Program.cs` |

## Module 9: Web Vulnerabilities & Hardening

| Lesson | Folder | Main files |
|---|---|---|
| 9.1 XSS, Content Security Policy and security headers | [01-XssAndCsp](Module09-WebVulnerabilities/01-XssAndCsp) | `SecurityHeaders.cs`, `Pages/Vulnerable.cshtml`, `Pages/Secure.cshtml`, `Pages/WithCsp.cshtml` |
| 9.2 CSRF: automatic protection in .NET 11 and antiforgery tokens | [02-Csrf](Module09-WebVulnerabilities/02-Csrf) | `Shop/Program.cs`, `SameOriginExtensions.cs`, `EvilSite/wwwroot/index.html` |
| 9.3 SQL injection, SSRF and open redirect | [03-InjectionSsrfOpenRedirect](Module09-WebVulnerabilities/03-InjectionSsrfOpenRedirect) | `SqlEndpoints.cs`, `PreviewEndpoints.cs`, `RedirectEndpoints.cs` |
| 9.4 CORS configuration | [04-Cors](Module09-WebVulnerabilities/04-Cors) | `Api/Program.cs`, `Web/wwwroot/index.html` |
| 9.5 Input validation with AddValidation, model binding pitfalls and over-posting | [05-InputValidation](Module09-WebVulnerabilities/05-InputValidation) | `Program.cs`, `Contracts.cs` |
