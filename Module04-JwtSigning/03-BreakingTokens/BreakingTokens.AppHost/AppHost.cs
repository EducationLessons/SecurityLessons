var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../BreakingTokens.Api/BreakingTokens.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
