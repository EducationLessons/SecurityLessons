var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../TokenStructure.Api/TokenStructure.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
