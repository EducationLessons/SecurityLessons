using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace KeycloakSetup.Setup;

// 2- A thin client for the Keycloak Admin REST API. It logs in as the admin of the container.
public class KeycloakAdmin(HttpClient http, ILogger<KeycloakAdmin> logger)
{
    public async Task LoginAsync()
    {
        var response = await http.PostAsync("/realms/master/protocol/openid-connect/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password", ["client_id"] = "admin-cli", ["username"] = "admin", ["password"] = "admin"
            }));
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", json.GetProperty("access_token").GetString());
    }

    public async Task PostAsync(string path, object body)
    {
        var response = await http.PostAsJsonAsync(path, body);
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            logger.LogInformation("Already there: {Path}", path); // so the setup can run again
            return;
        }

        response.EnsureSuccessStatusCode();
    }

    public async Task PutAsync(string path) => (await http.PutAsync(path, null)).EnsureSuccessStatusCode();

    public Task<JsonElement> GetAsync(string path) => http.GetFromJsonAsync<JsonElement>(path);

    // Keycloak needs its own ids in many addresses, so we look them up by name.
    public async Task<string> FindIdAsync(string path, string property, string value) =>
        (await GetAsync(path)).EnumerateArray()
            .First(item => item.GetProperty(property).GetString() == value)
            .GetProperty("id").GetString()!;
}
