using System.Security.Cryptography.X509Certificates;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 6- One HttpClient for each certificate, and one without.
var folder = builder.Configuration["Certificates:Folder"]!;
builder.Services.AddHttpClient("none");
foreach (var name in new[] { "acme", "mallory" })
{
    builder.Services.AddHttpClient(name).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ClientCertificateOptions = ClientCertificateOption.Manual,
        ClientCertificates = { X509CertificateLoader.LoadPkcs12FromFile(Path.Combine(folder, $"{name}.pfx"), "demo-password") }
    });
}

var app = builder.Build();

app.MapDefaultEndpoints();

// 7- Call the API as "acme", as "mallory" or with no certificate at all.
app.MapGet("/call-as/{name}", async (string name, IHttpClientFactory factory) =>
{
    var response = await factory.CreateClient(name).GetAsync("https://localhost:7703/partner/orders");
    return new { Status = (int)response.StatusCode, Body = await response.Content.ReadAsStringAsync() };
});

app.Run();
