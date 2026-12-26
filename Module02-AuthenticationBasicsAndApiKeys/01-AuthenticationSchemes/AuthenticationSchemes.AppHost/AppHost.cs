var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../AuthenticationSchemes.Api/AuthenticationSchemes.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
