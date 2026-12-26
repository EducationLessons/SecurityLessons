using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddRazorPages();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // 1- Protect the cookie itself.
        options.Cookie.Name = "__Host-Session";                   // the browser accepts it only with Secure and Path=/
        options.Cookie.HttpOnly = true;                           // JavaScript cannot read it
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;  // sent only over HTTPS
        options.Cookie.SameSite = SameSiteMode.Lax;               // not sent with POST requests from other sites

        // 2- Limit how long a login lives. An active user stays logged in.
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;

        // 3- Where a browser goes when a page needs a login.
        options.LoginPath = "/Login";
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapRazorPages();

// 6- An API endpoint in the same app. Without a login it answers 401, not a redirect (since .NET 10).
app.MapGet("/api/profile", (ClaimsPrincipal user) => new { user.Identity!.Name }).RequireAuthorization();

app.Run();
