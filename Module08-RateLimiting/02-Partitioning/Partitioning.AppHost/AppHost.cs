var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../Partitioning.Api/Partitioning.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
