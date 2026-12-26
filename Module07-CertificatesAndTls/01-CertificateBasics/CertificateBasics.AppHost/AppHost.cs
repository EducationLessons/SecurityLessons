var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../CertificateBasics.Api/CertificateBasics.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
