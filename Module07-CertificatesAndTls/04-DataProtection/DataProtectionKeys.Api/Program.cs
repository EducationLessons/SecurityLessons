using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 2- The key ring: where the keys are, and which app they belong to.
builder.Services.AddDataProtection()
    .SetApplicationName("shop")
    .PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration["KeyRing"]!))
    .SetDefaultKeyLifetime(TimeSpan.FromDays(90));

var app = builder.Build();

app.MapDefaultEndpoints();

// 3- Protect and unprotect. The purpose is part of the key: a value for one purpose does not work for another one.
app.MapGet("/protect", (string text, string purpose, IDataProtectionProvider provider) =>
    provider.CreateProtector(purpose).Protect(text));

app.MapGet("/unprotect", (string value, string purpose, IDataProtectionProvider provider) =>
{
    try
    {
        return new { Text = provider.CreateProtector(purpose).Unprotect(value) };
    }
    catch (CryptographicException)
    {
        return new { Text = "(cannot read this value)" };
    }
});

// 4- A practical example: a link for a password reset that works for 10 seconds.
app.MapGet("/reset-link", (string user, IDataProtectionProvider provider) =>
{
    var protector = provider.CreateProtector("password-reset").ToTimeLimitedDataProtector();
    return $"/reset?token={protector.Protect(user, TimeSpan.FromSeconds(10))}";
});

app.MapGet("/reset", (string token, IDataProtectionProvider provider) =>
{
    try
    {
        var user = provider.CreateProtector("password-reset").ToTimeLimitedDataProtector().Unprotect(token);
        return Results.Ok(new { Message = $"{user} may choose a new password" });
    }
    catch (CryptographicException)
    {
        return Results.BadRequest(new { Message = "This link is not valid any more" });
    }
});

app.Run();
