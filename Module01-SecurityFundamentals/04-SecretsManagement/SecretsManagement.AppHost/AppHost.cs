var builder = DistributedApplication.CreateBuilder(args);

// 4- A secret parameter. Aspire creates a random value here; the dashboard shows it masked.
var smtpPassword = builder.AddParameter("smtp-password", new GenerateParameterDefault { MinLength = 24, Special = false }, secret: true);

// 5- The API receives it as an environment variable. Two underscores mean one configuration level.
builder.AddDotnetProject("api", "../SecretsManagement.Api/SecretsManagement.Api.csproj")
    .WithEnvironment("Secrets__SmtpPassword", smtpPassword)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
