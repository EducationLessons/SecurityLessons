var builder = DistributedApplication.CreateBuilder(args);

// 1- The API speaks plain HTTP. Only the proxy talks to it.
var api = builder.AddDotnetProject("api", "../HttpsAndForwardedHeaders.Api/HttpsAndForwardedHeaders.Api.csproj");

// 2- The proxy is the public door: https://localhost:7123 and http://localhost:5123.
builder.AddDotnetProject("proxy", "../HttpsAndForwardedHeaders.Proxy/HttpsAndForwardedHeaders.Proxy.csproj")
    .WaitFor(api);

builder.Build().Run();
