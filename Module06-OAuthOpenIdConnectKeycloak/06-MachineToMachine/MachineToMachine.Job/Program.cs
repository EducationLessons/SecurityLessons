using MachineToMachine.Job;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<ClientCredentialsTokens>();
builder.Services.AddTransient<BearerTokenHandler>();

// 6- Every request of this client gets a token. The job itself does not see it.
builder.Services.AddHttpClient<OrdersClient>(client => client.BaseAddress = new Uri("http://localhost:5606"))
    .AddHttpMessageHandler<BearerTokenHandler>();
builder.Services.AddHostedService<ReportJob>();

var app = builder.Build();
app.MapDefaultEndpoints();
app.Run();
