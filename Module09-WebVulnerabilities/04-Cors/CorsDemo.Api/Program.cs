var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddCors(options =>
{
    // 1- Public data without a login: every website may read it.
    options.AddPolicy("Public", policy => policy.AllowAnyOrigin().WithMethods("GET"));

    // 2- Our own frontend: exactly this origin, these methods and these headers. Cookies are allowed.
    options.AddPolicy("Frontend", policy => policy
        .WithOrigins("http://localhost:5924")
        .WithMethods("GET", "PUT")
        .WithHeaders("Content-Type")
        .AllowCredentials());

    // 3- Do not copy this: every website may send requests with the user's cookie and read the answer.
    options.AddPolicy("Vulnerable", policy => policy
        .SetIsOriginAllowed(_ => true)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials());
});

var app = builder.Build();

app.UseCors();

app.MapDefaultEndpoints();

// 4- No policy: the browser does not give the answer to a script from another origin.
app.MapGet("/closed", () => new { Message = "No CORS policy" });
app.MapGet("/prices", () => new { Message = "Public prices" }).RequireCors("Public");
app.MapGet("/profile", () => new { Message = "Profile of Ali" }).RequireCors("Frontend");
app.MapPut("/profile", (Profile profile) => new { Message = $"Saved {profile.Name}" }).RequireCors("Frontend");
app.MapDelete("/profile", () => new { Message = "Deleted" }).RequireCors("Frontend");
app.MapGet("/vulnerable", () => new { Message = "Private data" }).RequireCors("Vulnerable");

app.Run();

record Profile(string Name);
