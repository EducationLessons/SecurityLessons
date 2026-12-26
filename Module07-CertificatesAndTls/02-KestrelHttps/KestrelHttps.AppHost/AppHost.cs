var builder = DistributedApplication.CreateBuilder(args);

// The password of the PFX file. Aspire creates it once and keeps it in the user secrets of this AppHost.
var password = builder.AddParameter("certificate-password",
    new GenerateParameterDefault { MinLength = 24, Special = false }, secret: true, persist: true);

builder.AddDotnetProject("api", "../KestrelHttps.Api/KestrelHttps.Api.csproj")
    .WithEnvironment("Certificate__Password", password);

builder.Build().Run();
