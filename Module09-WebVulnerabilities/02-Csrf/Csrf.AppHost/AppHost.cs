var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("shop", "../Csrf.Shop/Csrf.Shop.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("evilsite", "../Csrf.EvilSite/Csrf.EvilSite.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
