using Azure.Identity;
using Microsoft.Extensions.Options;
using SecretsManagement.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 6- Production: Azure Key Vault. Off in this lesson, because KeyVault:Uri is empty.
if (builder.Configuration["KeyVault:Uri"] is { Length: > 0 } vaultUri)
{
    builder.Configuration.AddAzureKeyVault(new Uri(vaultUri), new DefaultAzureCredential());
}

// 3- Stop at startup when a secret is missing, not at the first customer request.
builder.Services.AddOptions<SecretOptions>()
    .BindConfiguration("Secrets")
    .ValidateDataAnnotations()
    .ValidateOnStart();

var app = builder.Build();

app.MapDefaultEndpoints();

// 7- Shows where each secret comes from. It never returns the value itself.
app.MapGet("/secrets", (IOptions<SecretOptions> options, IConfiguration configuration) => new[]
{
    Describe("Secrets:PaymentApiKey", options.Value.PaymentApiKey, configuration),
    Describe("Secrets:SmtpPassword", options.Value.SmtpPassword, configuration)
});

app.Run();

static object Describe(string key, string value, IConfiguration configuration)
{
    // The last provider that has the key wins.
    var provider = ((IConfigurationRoot)configuration).Providers.Last(p => p.TryGet(key, out _));
    return new { Key = key, value.Length, Source = provider.ToString() };
}
