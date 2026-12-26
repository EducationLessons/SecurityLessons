var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHttpForwarder();

var app = builder.Build();

// 3- TLS ends here. YARP calls the API over HTTP and adds X-Forwarded-For, X-Forwarded-Proto and X-Forwarded-Host.
app.MapForwarder("/{**path}", "http://localhost:5103");

app.Run();
