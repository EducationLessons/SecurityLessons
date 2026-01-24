using Scalar.AspNetCore;
using SecurityApp.API.Endpoints;
using SecurityApp.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseMiddleware<ApiKeyAuthenticationMiddleware>();

app.MapControllers();

// Minimal API endpoint'leri
app.MapProductEndpoints();

app.Run();