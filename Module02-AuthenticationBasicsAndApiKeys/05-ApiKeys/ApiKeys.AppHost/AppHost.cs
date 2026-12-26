var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../ApiKeys.Api/ApiKeys.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
