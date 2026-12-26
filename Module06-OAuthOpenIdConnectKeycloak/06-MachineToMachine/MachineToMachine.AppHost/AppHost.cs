var builder = DistributedApplication.CreateBuilder(args);

// 1- Keycloak in a container. It starts with the realm from the "realm" folder. Admin console: http://localhost:8606 (admin / admin)
var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "26.8.4")
    .WithArgs("start-dev", "--import-realm")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_USERNAME", "admin")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_PASSWORD", "admin")
    .WithBindMount("../realm", "/opt/keycloak/data/import", isReadOnly: true)
    .WithHttpEndpoint(port: 8606, targetPort: 8080)
    .WithHttpHealthCheck("/realms/shop");

var api = builder.AddDotnetProject("api", "../MachineToMachine.Api/MachineToMachine.Api.csproj").WaitFor(keycloak);

// The secret of the job comes from outside, as in production. This value is only for the demo realm.
builder.AddDotnetProject("job", "../MachineToMachine.Job/MachineToMachine.Job.csproj")
    .WithEnvironment("Keycloak__ClientSecret", "demo-secret-report-job")
    .WaitFor(api);

builder.Build().Run();
