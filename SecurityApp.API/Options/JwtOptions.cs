namespace SecurityApp.API.Options;

public class JwtOptions
{
    /// <summary>
    /// RSA private key in PEM format for signing tokens.
    /// Keep this secret and secure!
    /// </summary>
    public string PrivateKey { get; set; } = string.Empty;
    
    /// <summary>
    /// RSA public key in PEM format for validating tokens.
    /// Can be shared publicly.
    /// </summary>
    public string PublicKey { get; set; } = string.Empty;
    
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; }
    
    /// <summary>
    /// Deprecated: Use PrivateKey and PublicKey for asymmetric encryption.
    /// </summary>
    [Obsolete("Use PrivateKey and PublicKey for asymmetric encryption")]
    public string SecretKey { get; set; } = string.Empty;
}
