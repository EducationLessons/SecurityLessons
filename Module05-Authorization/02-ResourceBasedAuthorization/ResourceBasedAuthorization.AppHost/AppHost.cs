var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../ResourceBasedAuthorization.Api/ResourceBasedAuthorization.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
