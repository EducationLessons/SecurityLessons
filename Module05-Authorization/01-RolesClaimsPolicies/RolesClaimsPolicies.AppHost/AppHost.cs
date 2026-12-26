var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../RolesClaimsPolicies.Api/RolesClaimsPolicies.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
