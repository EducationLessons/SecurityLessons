using OAuthFlows.Web;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHttpClient<Keycloak>();

var app = builder.Build();

app.MapDefaultEndpoints();
app.MapAuthorizationCodeFlow();
app.MapOtherFlows();

app.Run();
