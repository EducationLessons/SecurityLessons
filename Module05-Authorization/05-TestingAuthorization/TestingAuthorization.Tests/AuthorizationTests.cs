using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TestingAuthorization.Tests;

public class AuthorizationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // 4- One line for each combination: who, what, and the expected answer.
    [Theory]
    [InlineData(null, "GET", "/products", HttpStatusCode.OK)]
    [InlineData(null, "GET", "/orders", HttpStatusCode.Unauthorized)]
    [InlineData("customer", "GET", "/orders", HttpStatusCode.OK)]
    [InlineData(null, "DELETE", "/orders/1", HttpStatusCode.Unauthorized)]
    [InlineData("customer", "DELETE", "/orders/1", HttpStatusCode.Forbidden)]
    [InlineData("admin", "DELETE", "/orders/1", HttpStatusCode.OK)]
    public async Task Endpoint_answers_as_expected(string? role, string method, string path, HttpStatusCode expected)
    {
        var client = factory.CreateClientFor(role);

        var response = await client.SendAsync(
            new HttpRequestMessage(new HttpMethod(method), path), TestContext.Current.CancellationToken);

        Assert.Equal(expected, response.StatusCode);
    }

    // 5- A new public endpoint must be added to this list on purpose. Otherwise the test fails.
    [Fact]
    public void Only_known_endpoints_are_public()
    {
        var publicEndpoints = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .Select(e => e.RoutePattern.RawText)
            .Order();

        Assert.Equal(["/alive", "/health", "/products"], publicEndpoints);
    }
}
