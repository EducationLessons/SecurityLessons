using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace SigningAlgorithms.Api;

// 1- Creates the keys on the first start and keeps them in the "keys" folder. Git ignores this folder.
public class KeyStore(IHostEnvironment environment)
{
    private readonly string _folder = Path.Combine(environment.ContentRootPath, "keys");

    // 2- HS256: one secret. The same 32 bytes sign and verify.
    public SymmetricSecurityKey Hmac() => new(Convert.FromBase64String(
        LoadOrCreate("hs256.txt", () => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)))));

    // 3- RS256 and ES256: a key pair. This is the private half, and only the login server may have it.
    public RSA RsaPrivate()
    {
        var rsa = RSA.Create();
        rsa.ImportFromPem(LoadOrCreate("rs256.pem", () => RSA.Create(2048).ExportPkcs8PrivateKeyPem()));
        return rsa;
    }

    public ECDsa EcPrivate()
    {
        var ec = ECDsa.Create();
        ec.ImportFromPem(LoadOrCreate("es256.pem", () => ECDsa.Create(ECCurve.NamedCurves.nistP256).ExportPkcs8PrivateKeyPem()));
        return ec;
    }

    // 4- The public half. Everybody may see it: it can verify, but not sign.
    public SecurityKey PublicOnly(string algorithm)
    {
        if (algorithm == SecurityAlgorithms.RsaSha256)
        {
            return new RsaSecurityKey(RsaPrivate().ExportParameters(includePrivateParameters: false));
        }

        return new ECDsaSecurityKey(ECDsa.Create(EcPrivate().ExportParameters(includePrivateParameters: false)));
    }

    private string LoadOrCreate(string file, Func<string> create)
    {
        Directory.CreateDirectory(_folder);
        var path = Path.Combine(_folder, file);
        if (!File.Exists(path))
        {
            File.WriteAllText(path, create(), Encoding.ASCII);
        }

        return File.ReadAllText(path);
    }
}
