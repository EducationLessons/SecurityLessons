var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../AspNetCoreIdentity.Api/AspNetCoreIdentity.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
