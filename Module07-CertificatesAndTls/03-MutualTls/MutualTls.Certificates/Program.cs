using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

// 1- Runs once before the other projects and writes the certificates into the folder "certs".
var folder = args[0];
Directory.CreateDirectory(folder);

// Our own CA. The API trusts every client certificate that this CA has signed.
using var partnerCa = CreateCa("Partner CA");
File.WriteAllText(Path.Combine(folder, "partner-ca.crt"), partnerCa.ExportCertificatePem()); // only the public part

// 2- One certificate for the partner "acme", and one from a CA that the API does not know.
WriteClient("acme", partnerCa);
using var foreignCa = CreateCa("Foreign CA");
WriteClient("mallory", foreignCa);

Console.WriteLine($"Certificates written to {Path.GetFullPath(folder)}");

X509Certificate2 CreateCa(string name)
{
    using var key = RSA.Create(2048);
    var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
    return request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(5));
}

void WriteClient(string name, X509Certificate2 ca)
{
    using var key = RSA.Create(2048);
    var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    // The purpose "client authentication".
    request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension([new Oid("1.3.6.1.5.5.7.3.2")], critical: false));

    using var certificate = request.Create(ca, DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(90), RandomNumberGenerator.GetBytes(16));
    using var withKey = certificate.CopyWithPrivateKey(key);
    File.WriteAllBytes(Path.Combine(folder, $"{name}.pfx"), withKey.Export(X509ContentType.Pfx, "demo-password"));
}
