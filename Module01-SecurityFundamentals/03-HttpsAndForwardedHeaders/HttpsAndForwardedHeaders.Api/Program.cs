using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 4- Which headers to read. By default they are accepted only from a proxy on the same machine.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor
        | ForwardedHeaders.XForwardedProto
        | ForwardedHeaders.XForwardedHost;
    // Proxy on another machine or container? Trust its network, nothing else:
    // options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("10.0.1.0/24"));
});

// 5- Where HTTP requests are sent: the public HTTPS port, which belongs to the proxy.
builder.Services.AddHttpsRedirection(options => options.HttpsPort = 7123);

// 6- HSTS: the browser uses only HTTPS for this site during the next 30 days.
builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(30);
    options.ExcludedHosts.Clear(); // only for this demo: localhost is excluded by default
});

var app = builder.Build();

// 7- Remember what the API sees before the forwarded headers are applied, to compare later.
app.Use((context, next) =>
{
    context.Items["before"] = Describe(context.Request);
    return next(context);
});

// 8- First the real scheme and host, then every middleware that depends on them.
app.UseForwardedHeaders();
app.UseHsts();
app.UseHttpsRedirection();

app.MapDefaultEndpoints();

// 9- The proof: the same request, before and after UseForwardedHeaders.
app.MapGet("/connection", (HttpContext context) => new
{
    Before = context.Items["before"],
    After = Describe(context.Request)
});

app.Run();

static string Describe(HttpRequest request) => $"{request.Scheme}://{request.Host}";
