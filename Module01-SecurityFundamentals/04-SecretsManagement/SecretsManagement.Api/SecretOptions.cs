using System.ComponentModel.DataAnnotations;

namespace SecretsManagement.Api;

// 1- The secrets this app needs. appsettings.json has the names with empty values, never the real ones.
public class SecretOptions
{
    [Required]
    public string PaymentApiKey { get; set; } = "";

    [Required]
    public string SmtpPassword { get; set; } = "";
}
