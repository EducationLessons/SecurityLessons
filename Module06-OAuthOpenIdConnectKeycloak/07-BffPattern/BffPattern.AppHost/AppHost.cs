var builder = DistributedApplication.CreateBuilder(args);

// 1- Keycloak in a container. It starts with the realm from the "realm" folder. Admin console: http://localhost:8607 (admin / admin)
var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "26.8.4")
    .WithArgs("start-dev", "--import-realm")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_USERNAME", "admin")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_PASSWORD", "admin")
    .WithBindMount("../realm", "/opt/keycloak/data/import", isReadOnly: true)
    .WithHttpEndpoint(port: 8607, targetPort: 8080)
    .WithHttpHealthCheck("/realms/shop");

builder.AddDotnetProject("api", "../BffPattern.Api/BffPattern.Api.csproj").WaitFor(keycloak);
builder.AddDotnetProject("bff", "../BffPattern.Bff/BffPattern.Bff.csproj").WaitFor(keycloak);

builder.Build().Run();
