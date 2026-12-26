using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Authentication.Certificate;
using Microsoft.AspNetCore.Server.Kestrel.Https;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 3- TLS level: ask every client for a certificate. AllowCertificate also lets clients without one connect.
builder.WebHost.ConfigureKestrel(kestrel => kestrel.ConfigureHttpsDefaults(https =>
{
    https.ClientCertificateMode = ClientCertificateMode.AllowCertificate;
    https.AllowAnyClientCertificate(); // the real check follows in the authentication handler
}));

// 4- Application level: accept only certificates that our partner CA has signed.
builder.Services.AddAuthentication(CertificateAuthenticationDefaults.AuthenticationScheme)
    .AddCertificate(options =>
    {
        options.AllowedCertificateTypes = CertificateTypes.Chained;
        options.ChainTrustValidationMode = X509ChainTrustMode.CustomRootTrust;
        options.CustomTrustStore = [X509CertificateLoader.LoadCertificateFromFile(builder.Configuration["Certificates:PartnerCa"]!)];
        options.RevocationMode = X509RevocationMode.NoCheck; // our small CA has no revocation list

        // 5- The certificate is real. Now decide who it is, and whether we know this partner.
        options.Events = new CertificateAuthenticationEvents
        {
            OnCertificateValidated = context =>
            {
                var partner = context.ClientCertificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
                if (partner != "acme")
                {
                    context.Fail("Unknown partner.");
                    return Task.CompletedTask;
                }

                context.Principal = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, partner)], context.Scheme.Name));
                context.Success();
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapGet("/partner/orders", (ClaimsPrincipal user) => new { Partner = user.Identity!.Name, Orders = new[] { 1, 2 } })
    .RequireAuthorization();

app.Run();
