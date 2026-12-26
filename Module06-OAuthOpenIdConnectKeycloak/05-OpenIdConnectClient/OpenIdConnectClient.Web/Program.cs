using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using OpenIdConnectClient.Web;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHttpClient();

// 3- Two schemes: the cookie remembers the user, OpenID Connect does the login.
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie(options => options.Events.OnValidatePrincipal = TokenRefresher.RefreshIfNeededAsync)
    .AddOpenIdConnect(options =>
    {
        // 4- Who we are, and where Keycloak is. PKCE and state are on by default.
        options.Authority = "http://localhost:8605/realms/shop";
        options.RequireHttpsMetadata = false; // only for local HTTP
        options.ClientId = "shop-web";
        options.ClientSecret = "demo-secret-shop-web"; // only for this lesson: a real secret never goes into the code
        options.ResponseType = "code";
        options.Scope.Add("orders.read");

        // 5- Keep the tokens in the encrypted cookie. We need them to call the API, to refresh and to log out.
        options.SaveTokens = true;
        options.MapInboundClaims = false;
        options.TokenValidationParameters.NameClaimType = "name";
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

app.MapGet("/", (HttpContext context) => Results.Content(context.User.Identity!.IsAuthenticated
    ? $"<h1>Hello {context.User.Identity.Name}</h1><a href='/orders'>Orders</a> <a href='/logout'>Log out</a>"
    : "<h1>Hello stranger</h1><a href='/login'>Log in</a>", "text/html"));

// 6- Login: send the browser to Keycloak, and come back to the start page.
app.MapGet("/login", () => Results.Challenge(new AuthenticationProperties { RedirectUri = "/" }));

// 7- Logout: delete our cookie AND end the session at Keycloak.
app.MapGet("/logout", () => Results.SignOut(new AuthenticationProperties { RedirectUri = "/" },
    [CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme]));

// 8- Call the API in the name of the user.
app.MapGet("/orders", async (HttpContext context, HttpClient http) =>
{
    var request = new HttpRequestMessage(HttpMethod.Get, "http://localhost:5625/orders");
    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await context.GetTokenAsync("access_token"));
    var response = await http.SendAsync(request);
    return new
    {
        Status = (int)response.StatusCode,
        Body = await response.Content.ReadAsStringAsync(),
        TokenExpiresAt = await context.GetTokenAsync("expires_at")
    };
}).RequireAuthorization();

app.Run();
