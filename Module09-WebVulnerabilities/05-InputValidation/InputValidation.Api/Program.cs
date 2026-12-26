using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using InputValidation.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<UserStore>();

// 1- One line: every minimal API endpoint now checks the attributes of its parameters.
builder.Services.AddValidation();

// 2- Be strict with JSON: a property that we do not know is an error, not something to ignore.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapDefaultEndpoints();

// 5- The body is checked before this code runs. Invalid input never arrives here.
app.MapPost("/users", (RegisterRequest request, UserStore store) =>
{
    var user = store.Add(new User { Email = request.Email, Name = request.Name, Age = request.Age });
    return Results.Created($"/users/{user.Id}", new UserResponse(user.Id, user.Name, user.IsAdmin));
});

// 6- Route and query values can have rules, too.
app.MapGet("/users", (UserStore store, [Range(1, 50)] int take = 10) =>
    store.All().Take(take).Select(u => new UserResponse(u.Id, u.Name, u.IsAdmin)));

// 7- The mistake: the entity is the request. The caller can also set IsAdmin (over-posting).
app.MapPost("/vulnerable/users", (User user, UserStore store) => store.Add(user));

app.Run();
