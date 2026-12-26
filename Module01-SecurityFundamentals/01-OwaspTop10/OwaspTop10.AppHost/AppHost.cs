var builder = DistributedApplication.CreateBuilder(args);

// 1- Aspire starts the API and shows its logs in the dashboard.
builder.AddDotnetProject("api", "../OwaspTop10.Api/OwaspTop10.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
