var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../InputValidation.Api/InputValidation.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
