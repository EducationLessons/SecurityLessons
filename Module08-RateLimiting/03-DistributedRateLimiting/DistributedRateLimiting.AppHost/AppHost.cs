var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis");

// 1- Two instances of the same API behind one address. Aspire spreads the connections over them.
builder.AddDotnetProject("api", "../DistributedRateLimiting.Api/DistributedRateLimiting.Api.csproj")
    .WithReference(redis)
    .WaitFor(redis)
    .WithReplicas(2);

builder.Build().Run();
