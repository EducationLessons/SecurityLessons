var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../SigningAlgorithms.Api/SigningAlgorithms.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
