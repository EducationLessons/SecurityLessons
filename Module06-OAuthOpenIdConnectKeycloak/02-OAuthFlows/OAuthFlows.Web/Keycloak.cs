using System.Text.Json;

namespace OAuthFlows.Web;

// The two addresses of Keycloak that every flow uses.
public class Keycloak(HttpClient http)
{
    public const string BaseUrl = "http://localhost:8602/realms/shop/protocol/openid-connect";

    public async Task<JsonElement> PostAsync(string endpoint, Dictionary<string, string> form)
    {
        var response = await http.PostAsync($"{BaseUrl}/{endpoint}", new FormUrlEncodedContent(form));
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
