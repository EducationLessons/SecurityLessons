var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../InjectionAndSsrf.Api/InjectionAndSsrf.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("partner", "../InjectionAndSsrf.Partner/InjectionAndSsrf.Partner.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
