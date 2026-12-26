var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var app = builder.Build();

app.MapDefaultEndpoints();

app.MapGet("/news", () => "News from our partner");

// The partner was hacked, or simply has a redirect. It sends the caller to an internal address of the shop.
app.MapGet("/tricky", () => Results.Redirect("http://localhost:5903/internal/config"));

app.Run();
