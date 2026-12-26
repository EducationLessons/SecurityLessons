using OwaspTop10.Api;

// 2- The whole app: two groups of endpoints, one with bugs and one without.
var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<ShopData>();

var app = builder.Build();

// 14- Turns every unhandled exception into a 500 response without internal details.
app.UseExceptionHandler();

app.MapDefaultEndpoints();
app.MapVulnerableEndpoints();
app.MapSecureEndpoints();

app.Run();
