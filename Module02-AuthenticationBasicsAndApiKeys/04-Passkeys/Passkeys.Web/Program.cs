using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Passkeys.Web;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=passkeys.db"));

// 1- Schema version 3 adds the passkey table to ASP.NET Core Identity.
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3)
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 2- A passkey belongs to one domain. A fake site with another domain cannot use it.
builder.Services.Configure<IdentityPasskeyOptions>(options => options.ServerDomain = "localhost");
builder.Services.AddAuthorization();

var app = builder.Build();

// Creates passkeys.db on the first run. Delete the file to start again.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapPasskeyEndpoints();

app.MapGet("/me", (ClaimsPrincipal user) => new { user.Identity!.Name }).RequireAuthorization();
app.MapPost("/logout", (SignInManager<IdentityUser> signIn) => signIn.SignOutAsync());

app.Run();
