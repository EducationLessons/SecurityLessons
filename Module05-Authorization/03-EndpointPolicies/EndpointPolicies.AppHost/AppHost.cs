var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../EndpointPolicies.Api/EndpointPolicies.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
