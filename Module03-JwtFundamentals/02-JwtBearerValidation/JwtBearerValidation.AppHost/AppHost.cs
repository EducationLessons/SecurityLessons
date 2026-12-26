var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../JwtBearerValidation.Api/JwtBearerValidation.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
