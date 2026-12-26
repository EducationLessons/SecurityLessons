var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../TestingAuthorization.Api/TestingAuthorization.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
