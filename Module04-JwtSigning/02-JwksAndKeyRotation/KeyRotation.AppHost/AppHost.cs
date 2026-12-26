var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("auth", "../KeyRotation.Auth/KeyRotation.Auth.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("api", "../KeyRotation.Api/KeyRotation.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
