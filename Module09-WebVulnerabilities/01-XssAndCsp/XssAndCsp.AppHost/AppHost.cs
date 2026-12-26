var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("web", "../XssAndCsp.Web/XssAndCsp.Web.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
