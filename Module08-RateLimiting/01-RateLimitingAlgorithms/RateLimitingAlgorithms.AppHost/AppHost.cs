var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../RateLimitingAlgorithms.Api/RateLimitingAlgorithms.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("client", "../RateLimitingAlgorithms.Client/RateLimitingAlgorithms.Client.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
