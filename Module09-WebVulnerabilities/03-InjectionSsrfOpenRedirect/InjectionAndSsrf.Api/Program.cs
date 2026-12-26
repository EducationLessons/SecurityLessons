using InjectionAndSsrf.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddDbContext<ShopDbContext>(options => options.UseSqlite("Data Source=shop.db"));

// 5- For addresses that come from users: do not follow redirects, wait only a short time, read only a little.
builder.Services.AddHttpClient("preview", client =>
{
    client.Timeout = TimeSpan.FromSeconds(3);
    client.MaxResponseContentBufferSize = 100_000;
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });

var app = builder.Build();

// Creates shop.db on the first run.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ShopDbContext>().Database.EnsureCreated();
}

app.MapDefaultEndpoints();
app.MapSqlEndpoints();
app.MapPreviewEndpoints();
app.MapRedirectEndpoints();

// 3- An internal address. It is meant only for programs on this server.
app.MapGet("/internal/config", (HttpContext context) =>
    context.Connection.RemoteIpAddress is { } ip && System.Net.IPAddress.IsLoopback(ip)
        ? Results.Ok(new { DatabasePassword = "very-secret" })
        : Results.NotFound());

app.Run();
