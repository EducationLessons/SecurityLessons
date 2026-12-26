using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.JsonWebTokens;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 2- This app is the client. Keycloak is the authorization server.
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie()
    .AddOpenIdConnect(options =>
    {
        options.Authority = "http://localhost:8601/realms/shop";
        options.RequireHttpsMetadata = false; // only for local HTTP
        options.ClientId = "shop-web";
        options.ClientSecret = "demo-secret-shop-web"; // only for this lesson: a real secret never goes into the code
        options.ResponseType = "code";
        options.SaveTokens = true;
        options.MapInboundClaims = false;

        // 3- Scopes: what the app asks for. "openid" brings an ID token, "orders.read" opens the orders API.
        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("orders.read");
    });
builder.Services.AddAuthorization();
builder.Services.AddHttpClient("orders", client => client.BaseAddress = new Uri("http://localhost:5621"));

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapGet("/", () => Results.Redirect("/tokens"));

// 4- The two tokens side by side.
app.MapGet("/tokens", async (HttpContext context) => new
{
    IdToken = Read(await context.GetTokenAsync("id_token")),
    AccessToken = Read(await context.GetTokenAsync("access_token"))
}).RequireAuthorization();

// 6- Call the API twice: with the right token and with the wrong one.
app.MapGet("/call-api", async (HttpContext context, IHttpClientFactory factory) => new
{
    WithAccessToken = await CallAsync(factory, await context.GetTokenAsync("access_token")),
    WithIdToken = await CallAsync(factory, await context.GetTokenAsync("id_token"))
}).RequireAuthorization();

app.Run();

static object Read(string? token)
{
    var jwt = new JsonWebToken(token);
    return new
    {
        jwt.Issuer,
        jwt.Audiences,
        Subject = jwt.Subject,
        Type = Claim("typ"),
        Name = Claim("name"),
        Email = Claim("email"),
        Scope = Claim("scope")
    };

    string? Claim(string name) => jwt.TryGetPayloadValue<string>(name, out var value) ? value : null;
}

static async Task<string> CallAsync(IHttpClientFactory factory, string? token)
{
    var request = new HttpRequestMessage(HttpMethod.Get, "/orders") { Headers = { Authorization = new AuthenticationHeaderValue("Bearer", token) } };
    var response = await factory.CreateClient("orders").SendAsync(request);
    return $"{(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}";
}
