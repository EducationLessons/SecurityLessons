using System.Net.Http.Headers;
using System.Text.Json;

namespace MachineToMachine.Job;

// 4- Gets a token with the client's own id and secret, and keeps it until shortly before it ends.
public class ClientCredentialsTokens(IHttpClientFactory factory, IConfiguration configuration, ILogger<ClientCredentialsTokens> logger)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private string _token = "";
    private DateTimeOffset _expiresAt;

    public async Task<string> GetAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken); // only one request at a time asks Keycloak
        try
        {
            if (_expiresAt > DateTimeOffset.UtcNow.AddSeconds(10))
            {
                return _token;
            }

            var response = await factory.CreateClient().PostAsync(configuration["Keycloak:TokenEndpoint"],
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials",
                    ["client_id"] = configuration["Keycloak:ClientId"]!,
                    ["client_secret"] = configuration["Keycloak:ClientSecret"]!,
                    ["scope"] = "orders.read"
                }), cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
            _token = json.GetProperty("access_token").GetString()!;
            _expiresAt = DateTimeOffset.UtcNow.AddSeconds(json.GetProperty("expires_in").GetInt32());
            logger.LogInformation("New token from Keycloak, valid until {ExpiresAt:T}", _expiresAt);
            return _token;
        }
        finally
        {
            _gate.Release();
        }
    }
}

// 5- Adds the token to each outgoing request.
public class BearerTokenHandler(ClientCredentialsTokens tokens) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await tokens.GetAsync(cancellationToken));
        return await base.SendAsync(request, cancellationToken);
    }
}
