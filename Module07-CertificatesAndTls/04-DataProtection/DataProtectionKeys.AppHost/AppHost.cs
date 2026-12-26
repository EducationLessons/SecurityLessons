var builder = DistributedApplication.CreateBuilder(args);

// 1- The same app three times. Servers 1 and 2 share a key ring, server 3 has its own.
AddServer("server1", port: 5704, keyRing: "key-ring-shared");
AddServer("server2", port: 5714, keyRing: "key-ring-shared");
AddServer("server3", port: 5724, keyRing: "key-ring-alone");

builder.Build().Run();

void AddServer(string name, int port, string keyRing) =>
    builder.AddDotnetProject(name, "../DataProtectionKeys.Api/DataProtectionKeys.Api.csproj")
        .WithEndpoint("http", endpoint => endpoint.Port = port)
        .WithEnvironment("KeyRing", Path.Combine(builder.AppHostDirectory, "..", keyRing))
        .WithHttpHealthCheck("/health");
