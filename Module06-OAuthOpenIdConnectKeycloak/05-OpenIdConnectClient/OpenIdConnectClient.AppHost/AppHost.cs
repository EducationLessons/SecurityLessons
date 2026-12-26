var builder = DistributedApplication.CreateBuilder(args);

// 1- Keycloak in a container. It starts with the realm from the "realm" folder. Admin console: http://localhost:8605 (admin / admin)
var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "26.8.4")
    .WithArgs("start-dev", "--import-realm")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_USERNAME", "admin")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_PASSWORD", "admin")
    .WithBindMount("../realm", "/opt/keycloak/data/import", isReadOnly: true)
    .WithHttpEndpoint(port: 8605, targetPort: 8080)
    .WithHttpHealthCheck("/realms/shop");

builder.AddDotnetProject("api", "../OpenIdConnectClient.Api/OpenIdConnectClient.Api.csproj").WaitFor(keycloak);
builder.AddDotnetProject("web", "../OpenIdConnectClient.Web/OpenIdConnectClient.Web.csproj").WaitFor(keycloak);

builder.Build().Run();
