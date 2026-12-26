using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace KestrelHttps.Api;

// Holds the certificate that Kestrel uses right now, and loads it again when the file changes.
public class CertificateStore : IDisposable
{
    private readonly string _path;
    private readonly string _password;
    private readonly FileSystemWatcher _watcher;

    public CertificateStore(string folder, string password)
    {
        Directory.CreateDirectory(folder);
        _path = Path.Combine(folder, "server.pfx");
        _password = password;
        if (!File.Exists(_path))
        {
            WriteNew();
        }

        Current = Load();

        // 3- Something renews the file, for example a script or cert-manager. We only watch it.
        _watcher = new FileSystemWatcher(folder, "server.pfx") { EnableRaisingEvents = true };
        _watcher.Renamed += (_, _) => Current = Load();
    }

    public X509Certificate2 Current { get; private set; }

    // 1- A PFX file has the certificate and the private key, protected by a password.
    private X509Certificate2 Load() => X509CertificateLoader.LoadPkcs12FromFile(_path, _password);

    // 4- For the lesson we play the certificate authority ourselves and write a new self-signed certificate.
    public void WriteNew()
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var request = new CertificateRequest("CN=localhost", key, HashAlgorithmName.SHA256);
        var names = new SubjectAlternativeNameBuilder();
        names.AddDnsName("localhost");
        request.CertificateExtensions.Add(names.Build());
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5), DateTimeOffset.UtcNow.AddDays(90));

        // Write to another file first and rename it, so that nobody reads a half-written file.
        File.WriteAllBytes(_path + ".tmp", certificate.Export(X509ContentType.Pfx, _password));
        File.Move(_path + ".tmp", _path, overwrite: true);
    }

    public void Dispose() => _watcher.Dispose();
}
