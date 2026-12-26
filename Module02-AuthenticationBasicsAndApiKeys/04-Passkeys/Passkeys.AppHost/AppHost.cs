var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("web", "../Passkeys.Web/Passkeys.Web.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
