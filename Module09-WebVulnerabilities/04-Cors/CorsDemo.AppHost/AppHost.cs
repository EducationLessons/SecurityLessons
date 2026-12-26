var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../CorsDemo.Api/CorsDemo.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("web", "../CorsDemo.Web/CorsDemo.Web.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
