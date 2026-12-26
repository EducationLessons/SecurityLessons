using System.Security.Cryptography.X509Certificates;
using CertificateBasics.Api;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
var app = builder.Build();
app.MapDefaultEndpoints();

// 3- Our own small world: one root that we trust, one that we do not, and four certificates.
var trustedRoot = CertificateFactory.CreateRoot("Shop Root CA");
var foreignRoot = CertificateFactory.CreateRoot("Unknown Root CA");

var certificates = new Dictionary<string, X509Certificate2>
{
    ["good"] = CertificateFactory.CreateForHost("shop.example", trustedRoot, DateTimeOffset.UtcNow.AddDays(1)),
    ["expired"] = CertificateFactory.CreateForHost("shop.example", trustedRoot, DateTimeOffset.UtcNow.AddDays(-2)),
    ["unknown-root"] = CertificateFactory.CreateForHost("shop.example", foreignRoot, DateTimeOffset.UtcNow.AddDays(1)),
    ["other-host"] = CertificateFactory.CreateForHost("evil.example", trustedRoot, DateTimeOffset.UtcNow.AddDays(1))
};

// 4- What is inside a certificate?
app.MapGet("/certificates/{name}", (string name) => certificates.TryGetValue(name, out var certificate)
    ? Results.Ok(new
    {
        certificate.Subject,
        certificate.Issuer,
        certificate.NotBefore,
        certificate.NotAfter,
        certificate.Thumbprint,
        PublicKey = certificate.PublicKey.Oid.FriendlyName,
        certificate.HasPrivateKey
    })
    : Results.NotFound());

// 5- The three questions of a browser: is the chain good, is the date good, is it the right name?
app.MapGet("/check/{name}", (string name) =>
{
    if (!certificates.TryGetValue(name, out var certificate))
    {
        return Results.NotFound();
    }

    using var chain = new X509Chain();
    chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust; // trust only our root, not the roots of the computer
    chain.ChainPolicy.CustomTrustStore.Add(trustedRoot);
    chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;    // our small CA has no revocation list

    var chainIsValid = chain.Build(certificate);
    return Results.Ok(new
    {
        ChainIsValid = chainIsValid,
        Problems = chain.ChainStatus.Select(s => s.Status.ToString()),
        Path = chain.ChainElements.Select(e => e.Certificate.Subject),
        NameFits = certificate.MatchesHostname("shop.example")
    });
});

app.Run();
