using SecurityApp.API.Models;

namespace SecurityApp.API.Options;

public class OAuthOptions
{
    public List<OAuthClient> Clients { get; set; } = [];
}
