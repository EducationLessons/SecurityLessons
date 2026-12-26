using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace CertificateBasics.Api;

public static class CertificateFactory
{
    // 1- The root: a certificate authority (CA). It signs itself, because nobody is above it.
    public static X509Certificate2 CreateRoot(string name)
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(
            certificateAuthority: true, hasPathLengthConstraint: false, pathLengthConstraint: 0, critical: true));
        return request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-10), DateTimeOffset.UtcNow.AddYears(5));
    }

    // 2- A certificate for a website: the root signs it with the private key of the root.
    public static X509Certificate2 CreateForHost(string host, X509Certificate2 root, DateTimeOffset notAfter)
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var request = new CertificateRequest($"CN={host}", key, HashAlgorithmName.SHA256);

        // The names for which this certificate is valid. Browsers look only here.
        var names = new SubjectAlternativeNameBuilder();
        names.AddDnsName(host);
        request.CertificateExtensions.Add(names.Build());

        return request.Create(root, notAfter.AddDays(-1), notAfter, serialNumber: RandomNumberGenerator.GetBytes(16));
    }
}
