var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../SecurityPipeline.Api/SecurityPipeline.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
