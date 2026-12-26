var builder = DistributedApplication.CreateBuilder(args);

// 1- An empty Keycloak. Admin console: http://localhost:8603 (admin / admin)
var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "26.8.4")
    .WithArgs("start-dev")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_USERNAME", "admin")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_PASSWORD", "admin")
    .WithHttpEndpoint(port: 8603, targetPort: 8080)
    .WithHttpHealthCheck("/realms/master");

builder.AddDotnetProject("setup", "../KeycloakSetup.Setup/KeycloakSetup.Setup.csproj").WaitFor(keycloak);

builder.Build().Run();
