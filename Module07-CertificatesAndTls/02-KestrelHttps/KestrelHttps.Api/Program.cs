using System.Security.Authentication;
using KestrelHttps.Api;
using Microsoft.AspNetCore.Connections.Features;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var certificates = new CertificateStore(
    folder: Path.Combine(builder.Environment.ContentRootPath, "certs"),
    password: builder.Configuration["Certificate:Password"] ?? throw new InvalidOperationException("Certificate:Password is missing."));

// 2- Kestrel asks for the certificate at each new connection. So a new one works without a restart.
builder.WebHost.ConfigureKestrel(kestrel => kestrel.ConfigureHttpsDefaults(https =>
{
    https.ServerCertificateSelector = (_, _) => certificates.Current;
    https.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13;
}));

var app = builder.Build();

app.MapDefaultEndpoints();

// 5- Which TLS version did the client and the server agree on, and with which certificate?
app.MapGet("/connection", (HttpContext context) => new
{
    Protocol = context.Features.Get<ITlsHandshakeFeature>()?.Protocol.ToString() ?? "no TLS",
    certificates.Current.Subject,
    certificates.Current.Thumbprint,
    certificates.Current.NotAfter
});

app.MapPost("/renew", () => certificates.WriteNew());

app.Run();
