using System.Text.Json;
using KeycloakSetup.Setup;
using Microsoft.AspNetCore.WebUtilities;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHttpClient<KeycloakAdmin>(client => client.BaseAddress = new Uri("http://localhost:8603"));
builder.Services.AddHttpClient("keycloak", client => client.BaseAddress = new Uri("http://localhost:8603"));

var app = builder.Build();

app.MapDefaultEndpoints();

// Creates everything. You can call it more than once.
app.MapPost("/setup", async (KeycloakAdmin admin) =>
{
    await admin.LoginAsync();
    await new ShopRealm(admin).CreateAsync();
    return new { Message = "Realm shop is ready. Look at it: http://localhost:8603/admin/master/console/#/shop" };
});

// 9- The proof: get a token for ali and look inside. Try it with and without the scope.
app.MapGet("/token-claims", async (string? scope, IHttpClientFactory factory) =>
{
    var response = await factory.CreateClient("keycloak").PostAsync("/realms/shop/protocol/openid-connect/token",
        new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password", ["client_id"] = "shop-web", ["client_secret"] = "demo-secret-shop-web",
            ["username"] = "ali", ["password"] = "demo-password", ["scope"] = $"openid {scope}"
        }));
    var json = await response.Content.ReadFromJsonAsync<JsonElement>();
    var payload = json.GetProperty("access_token").GetString()!.Split('.')[1];
    var claims = JsonElement.Parse(WebEncoders.Base64UrlDecode(payload));

    return new[] { "iss", "aud", "azp", "scope", "preferred_username", "realm_access" }
        .Where(name => claims.TryGetProperty(name, out _))
        .ToDictionary(name => name, name => claims.GetProperty(name));
});

app.Run();
