var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("web", "../CookieAuthentication.Web/CookieAuthentication.Web.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
