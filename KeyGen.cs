using System.Security.Cryptography;

namespace KeyGen;

class Program
{
    static void Main()
    {
        using var rsa = RSA.Create(2048);
        
        var privateKey = rsa.ExportRSAPrivateKeyPem();
        var publicKey = rsa.ExportRSAPublicKeyPem();

        Console.WriteLine("=== RSA KEYS GENERATED ===\n");
        Console.WriteLine("PrivateKey:");
        Console.WriteLine(privateKey);
        Console.WriteLine("\nPublicKey:");
        Console.WriteLine(publicKey);
        
        Console.WriteLine("\n=== FOR APPSETTINGS.JSON (escaped) ===\n");
        Console.WriteLine($"\"PrivateKey\": \"{privateKey.Replace("\n", "\\n")}\",");
        Console.WriteLine($"\"PublicKey\": \"{publicKey.Replace("\n", "\\n")}\",");
    }
}
