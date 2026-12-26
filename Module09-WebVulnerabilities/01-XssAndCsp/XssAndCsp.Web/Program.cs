using XssAndCsp.Web;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddRazorPages();
builder.Services.AddSingleton<Guestbook>();

var app = builder.Build();

app.MapDefaultEndpoints();

// The page /vulnerable gets no headers, so that you can see the attack work.
app.UseWhen(context => context.Request.Path != "/vulnerable", branch => branch.UseSecurityHeaders());

app.MapRazorPages();

app.Run();
