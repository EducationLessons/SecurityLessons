using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Yarp.ReverseProxy.Forwarder;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHttpForwarder();

// 3- The BFF does the login. The tokens stay on the server side, inside the encrypted HttpOnly cookie.
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.Cookie.Name = "__Host-bff";
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Events.OnRedirectToLogin = context => // JavaScript needs a 401, not a login page
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    })
    .AddOpenIdConnect(options =>
    {
        options.Authority = "http://localhost:8607/realms/shop";
        options.RequireHttpsMetadata = false; // only for local HTTP
        options.ClientId = "shop-web";
        options.ClientSecret = "demo-secret-shop-web"; // only for this lesson: a real secret never goes into the code
        options.ResponseType = "code";
        options.Scope.Add("orders.read");
        options.SaveTokens = true;
        options.MapInboundClaims = false;
        options.TokenValidationParameters.NameClaimType = "name";
    });

// 4- For the JavaScript endpoints: the cookie scheme answers 401 instead of starting a login.
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Spa", policy => policy
        .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser());

var app = builder.Build();

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

// 5- Login and logout are normal links: the browser really leaves the page.
app.MapGet("/bff/login", () => Results.Challenge(new AuthenticationProperties { RedirectUri = "/" }));
app.MapGet("/bff/logout", () => Results.SignOut(new AuthenticationProperties { RedirectUri = "/" },
    [CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme]));

// 6- What the page may know about the user. No token in the answer.
app.MapGet("/bff/user", (ClaimsPrincipal user) => new { user.Identity!.Name }).RequireAuthorization("Spa");

// 7- Every call to /api needs our own header. Another site cannot send it without our permission (CORS).
app.MapForwarder("/api/{**path}", "http://localhost:5627", ForwarderRequestConfig.Empty, new AddTokenTransformer())
    .RequireAuthorization("Spa")
    .AddEndpointFilter(async (context, next) =>
        context.HttpContext.Request.Headers["X-CSRF"] == "1" ? await next(context) : Results.BadRequest("X-CSRF header is missing."));

app.Run();

// 8- Replace the cookie with the access token on the way to the API, and remove the prefix /api.
class AddTokenTransformer : HttpTransformer
{
    public override async ValueTask TransformRequestAsync(
        HttpContext context, HttpRequestMessage request, string destination, CancellationToken cancellationToken)
    {
        await base.TransformRequestAsync(context, request, destination, cancellationToken);
        request.RequestUri = new Uri(destination + context.Request.Path.Value!["/api".Length..] + context.Request.QueryString);
        request.Headers.Remove("Cookie");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await context.GetTokenAsync("access_token"));
    }
}
