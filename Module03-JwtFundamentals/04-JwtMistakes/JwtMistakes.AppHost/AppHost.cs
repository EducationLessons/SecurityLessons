var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("web", "../JwtMistakes.Web/JwtMistakes.Web.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
