using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using ResourceBasedAuthorization.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();

// 5- Connect names, requirements and handlers.
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Adults", policy => policy.AddRequirements(new MinimumAgeRequirement(18)))
    .AddPolicy("EditDocument", policy => policy.AddRequirements(new EditDocumentRequirement()));
builder.Services.AddSingleton<IAuthorizationHandler, MinimumAgeHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, DocumentOwnerHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, DocumentEditorHandler>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

var documents = new List<Document> { new(1, "ali", "Holiday plan"), new(2, "ayse", "Price list") };

app.MapPost("/login", (string name, string role, DateOnly birthDate) => Results.SignIn(new ClaimsPrincipal(new ClaimsIdentity(
[
    new Claim(ClaimTypes.Name, name),
    new Claim(ClaimTypes.Role, role),
    new Claim("birth_date", birthDate.ToString("yyyy-MM-dd"))
], CookieAuthenticationDefaults.AuthenticationScheme))));

// 6- The rule needs only the user, so the endpoint can name it.
app.MapGet("/wine", () => new { Message = "Wine list" }).RequireAuthorization("Adults");

// 7- The rule needs the document. Load it first, then ask IAuthorizationService.
app.MapPut("/documents/{id:int}", async (
    int id, EditRequest request, ClaimsPrincipal user, IAuthorizationService authorization) =>
{
    var document = documents.Find(d => d.Id == id);
    if (document is null)
    {
        return Results.NotFound();
    }

    var result = await authorization.AuthorizeAsync(user, document, "EditDocument");
    if (!result.Succeeded)
    {
        return Results.Forbid();
    }

    document.Title = request.Title;
    return Results.Ok(document);
}).RequireAuthorization();

app.Run();

record EditRequest(string Title);
