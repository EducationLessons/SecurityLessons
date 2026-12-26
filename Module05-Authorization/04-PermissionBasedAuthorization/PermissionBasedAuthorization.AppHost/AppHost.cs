var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../PermissionBasedAuthorization.Api/PermissionBasedAuthorization.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
