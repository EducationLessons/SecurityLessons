var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../RefreshTokens.Api/RefreshTokens.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
