using System.Security.Cryptography;

namespace SecurityApp.API.Helpers;

/// <summary>
/// Helper class to generate RSA key pairs for JWT signing.
/// Use this in development to generate keys programmatically.
/// </summary>
public static class RsaKeyGenerator
{
    /// <summary>
    /// Generates a new RSA key pair (2048-bit).
    /// Returns (PrivateKey, PublicKey) in PEM format.
    /// </summary>
    public static (string PrivateKey, string PublicKey) GenerateKeyPair()
    {
        using var rsa = RSA.Create(2048);
        
        var privateKey = rsa.ExportRSAPrivateKeyPem();
        var publicKey = rsa.ExportRSAPublicKeyPem();
        
        return (privateKey, publicKey);
    }
    
    /// <summary>
    /// Generates keys and prints them to console.
    /// Useful for development setup.
    /// </summary>
    public static void GenerateAndPrintKeys()
    {
        var (privateKey, publicKey) = GenerateKeyPair();
        
        Console.WriteLine("=== RSA Key Pair Generated ===\n");
        
        Console.WriteLine("Private Key (keep secret!):");
        Console.WriteLine(privateKey);
        Console.WriteLine();
        
        Console.WriteLine("Public Key (can be shared):");
        Console.WriteLine(publicKey);
        Console.WriteLine();
        
        Console.WriteLine("??  SECURITY WARNINGS:");
        Console.WriteLine("1. Never commit private key to source control");
        Console.WriteLine("2. Use User Secrets for development");
        Console.WriteLine("3. Use Azure Key Vault or AWS Secrets Manager in production");
        Console.WriteLine("4. Rotate keys regularly");
    }
    
    /// <summary>
    /// Validates that a private key and public key are a matching pair.
    /// </summary>
    public static bool ValidateKeyPair(string privateKeyPem, string publicKeyPem)
    {
        try
        {
            using var rsaPrivate = RSA.Create();
            rsaPrivate.ImportFromPem(privateKeyPem);
            
            using var rsaPublic = RSA.Create();
            rsaPublic.ImportFromPem(publicKeyPem);
            
            // Test signing and verification
            var testData = "test"u8.ToArray();
            var signature = rsaPrivate.SignData(testData, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            var isValid = rsaPublic.VerifyData(testData, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            
            return isValid;
        }
        catch
        {
            return false;
        }
    }
}
