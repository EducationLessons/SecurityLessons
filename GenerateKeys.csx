using System.Security.Cryptography;

// Generate real RSA key pair
using var rsa = RSA.Create(2048);

var privateKey = rsa.ExportRSAPrivateKeyPem();
var publicKey = rsa.ExportRSAPublicKeyPem();

Console.WriteLine("=== GENERATED RSA KEYS ===\n");
Console.WriteLine("Copy these to appsettings.json:\n");

Console.WriteLine("\"PrivateKey\": \"" + privateKey.Replace("\n", "\\n") + "\",");
Console.WriteLine();
Console.WriteLine("\"PublicKey\": \"" + publicKey.Replace("\n", "\\n") + "\",");
