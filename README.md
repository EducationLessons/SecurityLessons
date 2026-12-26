# ASP.NET Core Security

.NET 11 and Aspire samples. Every module is a folder and every topic is a folder inside it, with its own code, `requests.http` and article.

Requirements: .NET 11 SDK and the Aspire CLI.

Each lesson folder has a `README.md` that says which file is about which topic, and in which order to read the code.

## Module 1: Security Fundamentals

| Lesson | Folder | Article | Main files |
|---|---|---|---|
| 1.1 OWASP Top 10 & OWASP API Security Top 10 | [01-OwaspTop10](Module01-SecurityFundamentals/01-OwaspTop10) | [read](https://dotnetacademy.dev/lesson/owasp-top-10-and-api-security-top-10-in-aspnet-core/553) | `VulnerableEndpoints.cs`, `SecureEndpoints.cs` |
| 1.2 Security pipeline: middleware order, ClaimsPrincipal, HttpContext.User | [02-SecurityPipeline](Module01-SecurityFundamentals/02-SecurityPipeline) | [read](https://dotnetacademy.dev/lesson/aspnet-core-security-pipeline-middleware-order-and-claimsprincipal/554) | `Program.cs`, `MembersOnlyExtensions.cs` |
| 1.3 HTTPS enforcement, HSTS and Forwarded Headers behind a reverse proxy | [03-HttpsAndForwardedHeaders](Module01-SecurityFundamentals/03-HttpsAndForwardedHeaders) | [read](https://dotnetacademy.dev/lesson/https-hsts-and-forwarded-headers-behind-a-reverse-proxy/555) | `Api/Program.cs`, `Proxy/Program.cs` |
| 1.4 Secrets management & vulnerable NuGet package scanning | [04-SecretsManagement](Module01-SecurityFundamentals/04-SecretsManagement) | [read](https://dotnetacademy.dev/lesson/secrets-management-and-vulnerable-nuget-package-scanning-in-net/556) | `Program.cs`, `SecretOptions.cs`, `SecretsManagement.Api.csproj` |

## Module 2: Authentication Basics & API Key Auth

| Lesson | Folder | Article | Main files |
|---|---|---|---|
| 2.1 Authentication schemes & handlers, multiple schemes | [01-AuthenticationSchemes](Module02-AuthenticationBasicsAndApiKeys/01-AuthenticationSchemes) | [read](https://dotnetacademy.dev/lesson/authentication-schemes-and-handlers-several-logins-in-one-api/557) | `Program.cs`, `BasicAuthenticationHandler.cs` |
| 2.2 Cookie authentication: HttpOnly, SameSite, 401/403 for API endpoints | [02-CookieAuthentication](Module02-AuthenticationBasicsAndApiKeys/02-CookieAuthentication) | [read](https://dotnetacademy.dev/lesson/cookie-authentication-in-aspnet-core-httponly-samesite-and-401-for-apis/558) | `Program.cs`, `Pages/Login.cshtml.cs` |
| 2.3 ASP.NET Core Identity: password hashing, lockout, 2FA | [03-AspNetCoreIdentity](Module02-AuthenticationBasicsAndApiKeys/03-AspNetCoreIdentity) | [read](https://dotnetacademy.dev/lesson/aspnet-core-identity-password-hashing-lockout-and-2fa/559) | `AccountEndpoints.cs`, `TwoFactorEndpoints.cs`, `Program.cs` |
| 2.4 Passkeys (WebAuthn) with ASP.NET Core Identity | [04-Passkeys](Module02-AuthenticationBasicsAndApiKeys/04-Passkeys) | [read](https://dotnetacademy.dev/lesson/passkeys-webauthn-with-aspnet-core-identity/560) | `PasskeyEndpoints.cs`, `wwwroot/passkeys.js` |
| 2.5 API keys: custom handler, hashing at rest, rotation & revocation | [05-ApiKeys](Module02-AuthenticationBasicsAndApiKeys/05-ApiKeys) | [read](https://dotnetacademy.dev/lesson/api-keys-in-aspnet-core-hashing-rotation-and-revocation/561) | `ApiKeyStore.cs`, `ApiKeyAuthenticationHandler.cs`, `KeyManagementEndpoints.cs` |

## Module 3: JWT Fundamentals

| Lesson | Folder | Article | Main files |
|---|---|---|---|
| 3.1 JWT structure and claims | [01-TokenStructure](Module03-JwtFundamentals/01-TokenStructure) | [read](https://dotnetacademy.dev/lesson/jwt-structure-and-claims-what-is-inside-a-token/562) | `Program.cs` |
| 3.2 JwtBearer setup and TokenValidationParameters | [02-JwtBearerValidation](Module03-JwtFundamentals/02-JwtBearerValidation) | [read](https://dotnetacademy.dev/lesson/jwtbearer-setup-and-tokenvalidationparameters-in-aspnet-core/563) | `Program.cs`, `TokenFactory.cs` |
| 3.3 Access tokens, refresh tokens and revocation | [03-RefreshTokens](Module03-JwtFundamentals/03-RefreshTokens) | [read](https://dotnetacademy.dev/lesson/access-tokens-refresh-tokens-and-revocation-in-aspnet-core/564) | `RefreshTokenStore.cs`, `AccessTokens.cs`, `Program.cs` |
| 3.4 Common JWT mistakes | [04-JwtMistakes](Module03-JwtFundamentals/04-JwtMistakes) | [read](https://dotnetacademy.dev/lesson/common-jwt-mistakes-alg-none-localstorage-and-long-lifetimes/565) | `VulnerableEndpoints.cs`, `Program.cs`, `wwwroot/index.html` |

## Module 4: JWT Signing: Symmetric vs Asymmetric

| Lesson | Folder | Article | Main files |
|---|---|---|---|
| 4.1 HS256 vs RS256 / ES256, key generation and storage | [01-SigningAlgorithms](Module04-JwtSigning/01-SigningAlgorithms) | [read](https://dotnetacademy.dev/lesson/hs256-vs-rs256-vs-es256-choosing-a-jwt-signing-algorithm-in-net/566) | `KeyStore.cs`, `Program.cs` |
| 4.2 JWKS endpoint and kid-based key rotation | [02-JwksAndKeyRotation](Module04-JwtSigning/02-JwksAndKeyRotation) | [read](https://dotnetacademy.dev/lesson/jwks-endpoint-and-jwt-key-rotation-with-kid/567) | `KeyRing.cs`, `Auth/Program.cs`, `Api/Program.cs` |
| 4.3 Hands-on: issue, validate and break tokens | [03-BreakingTokens](Module04-JwtSigning/03-BreakingTokens) | [read](https://dotnetacademy.dev/lesson/break-jwt-tokens-on-purpose-dotnet-user-jwts-and-a-token-lab/568) | `TokenLab.cs`, `Program.cs` |

## Module 5: Authorization

| Lesson | Folder | Article | Main files |
|---|---|---|---|
| 5.1 Role-, claims- and policy-based authorization | [01-RolesClaimsPolicies](Module05-Authorization/01-RolesClaimsPolicies) | [read](https://dotnetacademy.dev/lesson/role-claims-and-policy-based-authorization-in-aspnet-core/569) | `Program.cs`, `DemoLogin.cs` |
| 5.2 Requirements, handlers and resource-based authorization | [02-ResourceBasedAuthorization](Module05-Authorization/02-ResourceBasedAuthorization) | [read](https://dotnetacademy.dev/lesson/resource-based-authorization-requirements-and-handlers-in-aspnet-core/570) | `MinimumAge.cs`, `EditDocument.cs`, `Program.cs` |
| 5.3 Endpoint-level policies and secure by default | [03-EndpointPolicies](Module05-Authorization/03-EndpointPolicies) | [read](https://dotnetacademy.dev/lesson/endpoint-policies-and-setfallbackpolicy-secure-by-default/571) | `Program.cs` |
| 5.4 Permission-based authorization | [04-PermissionBasedAuthorization](Module05-Authorization/04-PermissionBasedAuthorization) | [read](https://dotnetacademy.dev/lesson/permission-based-authorization-in-aspnet-core/572) | `RequirePermissionAttribute.cs`, `PermissionHandler.cs`, `RolePermissions.cs` |
| 5.5 Testing authorization with WebApplicationFactory | [05-TestingAuthorization](Module05-Authorization/05-TestingAuthorization) | [read](https://dotnetacademy.dev/lesson/testing-authorization-with-webapplicationfactory/573) | `AuthorizationTests.cs`, `ApiFactory.cs`, `TestUserHandler.cs` |

## Module 6: OAuth 2.0 & OpenID Connect with Keycloak

| Lesson | Folder | Article | Main files |
|---|---|---|---|
| 6.1 OAuth roles, scopes, ID token vs access token | [01-RolesScopesTokens](Module06-OAuthOpenIdConnectKeycloak/01-RolesScopesTokens) | [read](https://dotnetacademy.dev/lesson/oauth-roles-scopes-id-token-vs-access-token/574) | `Web/Program.cs`, `Api/Program.cs` |
| 6.2 OAuth flows: Authorization Code + PKCE, Client Credentials, Device Code | [02-OAuthFlows](Module06-OAuthOpenIdConnectKeycloak/02-OAuthFlows) | [read](https://dotnetacademy.dev/lesson/oauth-flows-by-hand-authorization-code-with-pkce-client-credentials-device-code/575) | `AuthorizationCodeFlow.cs`, `OtherFlows.cs` |
| 6.3 Keycloak setup: realms, clients, users, roles, client scopes and mappers | [03-KeycloakSetup](Module06-OAuthOpenIdConnectKeycloak/03-KeycloakSetup) | [read](https://dotnetacademy.dev/lesson/keycloak-setup-with-c-realms-clients-roles-client-scopes-and-mappers/576) | `ShopRealm.cs`, `Program.cs` |
| 6.4 JwtBearer against Keycloak, role mapping with IClaimsTransformation | [04-JwtBearerWithKeycloak](Module06-OAuthOpenIdConnectKeycloak/04-JwtBearerWithKeycloak) | [read](https://dotnetacademy.dev/lesson/jwtbearer-with-keycloak-map-realm-roles-with-iclaimstransformation/577) | `Program.cs`, `KeycloakRolesTransformation.cs` |
| 6.5 ASP.NET Core as OIDC client: login, logout, token refresh | [05-OpenIdConnectClient](Module06-OAuthOpenIdConnectKeycloak/05-OpenIdConnectClient) | [read](https://dotnetacademy.dev/lesson/openid-connect-login-logout-and-token-refresh-in-aspnet-core/578) | `Web/Program.cs`, `TokenRefresher.cs` |
| 6.6 Machine-to-machine with Client Credentials | [06-MachineToMachine](Module06-OAuthOpenIdConnectKeycloak/06-MachineToMachine) | [read](https://dotnetacademy.dev/lesson/machine-to-machine-access-with-oauth-client-credentials-in-net/579) | `ClientCredentialsTokens.cs`, `ReportJob.cs`, `Api/Program.cs` |
| 6.7 BFF pattern for single-page apps | [07-BffPattern](Module06-OAuthOpenIdConnectKeycloak/07-BffPattern) | [read](https://dotnetacademy.dev/lesson/the-bff-pattern-for-single-page-apps-with-aspnet-core-and-yarp/580) | `Bff/Program.cs`, `wwwroot/app.js` |

## Module 7: Certificates & TLS

| Lesson | Folder | Article | Main files |
|---|---|---|---|
| 7.1 X.509 certificates, the chain of trust and development certificates | [01-CertificateBasics](Module07-CertificatesAndTls/01-CertificateBasics) | [read](https://dotnetacademy.dev/lesson/x509-certificates-and-the-chain-of-trust-in-net/581) | `CertificateFactory.cs`, `Program.cs` |
| 7.2 Kestrel HTTPS configuration, certificate storage and rotation | [02-KestrelHttps](Module07-CertificatesAndTls/02-KestrelHttps) | [read](https://dotnetacademy.dev/lesson/kestrel-https-pfx-files-and-certificate-rotation-without-a-restart/582) | `CertificateStore.cs`, `Program.cs` |
| 7.3 Mutual TLS and client-certificate authentication | [03-MutualTls](Module07-CertificatesAndTls/03-MutualTls) | [read](https://dotnetacademy.dev/lesson/mutual-tls-and-client-certificate-authentication-in-aspnet-core/583) | `Api/Program.cs`, `Client/Program.cs`, `Certificates/Program.cs` |
| 7.4 Data Protection API: purposes and a shared key ring | [04-DataProtection](Module07-CertificatesAndTls/04-DataProtection) | [read](https://dotnetacademy.dev/lesson/data-protection-in-aspnet-core-purposes-and-a-shared-key-ring/584) | `Api/Program.cs`, `AppHost.cs` |

## Module 8: Rate Limiting & Throttling

| Lesson | Folder | Article | Main files |
|---|---|---|---|
| 8.1 Rate limiting middleware: four algorithms, 429 and Retry-After | [01-RateLimitingAlgorithms](Module08-RateLimiting/01-RateLimitingAlgorithms) | [read](https://dotnetacademy.dev/lesson/rate-limiting-algorithms-in-aspnet-core-measured/585) | `Api/Program.cs`, `Client/Program.cs` |
| 8.2 Partitioning rate limits by IP address, user and API key | [02-Partitioning](Module08-RateLimiting/02-Partitioning) | [read](https://dotnetacademy.dev/lesson/partitioned-rate-limiting-by-ip-address-user-and-api-key/586) | `Program.cs`, `ApiKeyHandler.cs` |
| 8.3 Rate limits for several instances: Redis and gateway | [03-DistributedRateLimiting](Module08-RateLimiting/03-DistributedRateLimiting) | [read](https://dotnetacademy.dev/lesson/distributed-rate-limiting-with-redis-in-aspnet-core/587) | `RedisFixedWindow.cs`, `Program.cs` |

## Module 9: Web Vulnerabilities & Hardening

| Lesson | Folder | Article | Main files |
|---|---|---|---|
| 9.1 XSS, Content Security Policy and security headers | [01-XssAndCsp](Module09-WebVulnerabilities/01-XssAndCsp) | [read](https://dotnetacademy.dev/lesson/xss-and-content-security-policy-in-aspnet-core/588) | `SecurityHeaders.cs`, `Pages/Vulnerable.cshtml`, `Pages/Secure.cshtml`, `Pages/WithCsp.cshtml` |
| 9.2 CSRF: automatic protection in .NET 11 and antiforgery tokens | [02-Csrf](Module09-WebVulnerabilities/02-Csrf) | [read](https://dotnetacademy.dev/lesson/csrf-in-net-11-automatic-protection-and-its-gaps/589) | `Shop/Program.cs`, `SameOriginExtensions.cs`, `EvilSite/wwwroot/index.html` |
| 9.3 SQL injection, SSRF and open redirect | [03-InjectionSsrfOpenRedirect](Module09-WebVulnerabilities/03-InjectionSsrfOpenRedirect) | [read](https://dotnetacademy.dev/lesson/sql-injection-ssrf-and-open-redirect-in-aspnet-core/590) | `SqlEndpoints.cs`, `PreviewEndpoints.cs`, `RedirectEndpoints.cs` |
| 9.4 CORS configuration | [04-Cors](Module09-WebVulnerabilities/04-Cors) | [read](https://dotnetacademy.dev/lesson/cors-in-aspnet-core-what-it-allows-and-what-it-does-not-protect/591) | `Api/Program.cs`, `Web/wwwroot/index.html` |
| 9.5 Input validation with AddValidation, model binding pitfalls and over-posting | [05-InputValidation](Module09-WebVulnerabilities/05-InputValidation) | [read](https://dotnetacademy.dev/lesson/input-validation-in-minimal-apis-addvalidation-and-over-posting/592) | `Program.cs`, `Contracts.cs` |
