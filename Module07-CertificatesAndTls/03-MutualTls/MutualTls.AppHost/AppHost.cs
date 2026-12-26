var builder = DistributedApplication.CreateBuilder(args);

var folder = Path.Combine(builder.AppHostDirectory, "../certs");

var certificates = builder.AddDotnetProject("certificates", "../MutualTls.Certificates/MutualTls.Certificates.csproj")
    .WithArgs(folder);

// Both projects start after the certificates are there.
var api = builder.AddDotnetProject("api", "../MutualTls.Api/MutualTls.Api.csproj")
    .WithEnvironment("Certificates__PartnerCa", Path.Combine(folder, "partner-ca.crt"))
    .WaitForCompletion(certificates);

builder.AddDotnetProject("client", "../MutualTls.Client/MutualTls.Client.csproj")
    .WithEnvironment("Certificates__Folder", folder)
    .WaitForCompletion(certificates)
    .WaitFor(api);

builder.Build().Run();
