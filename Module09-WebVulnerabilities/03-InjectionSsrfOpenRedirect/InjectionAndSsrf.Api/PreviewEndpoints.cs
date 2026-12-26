namespace InjectionAndSsrf.Api;

public static class PreviewEndpoints
{
    // 6- The only places from which we load previews.
    private static readonly HashSet<string> AllowedHosts = ["localhost:5923"];

    public static void MapPreviewEndpoints(this WebApplication app)
    {
        // 4- The bug: our server opens every address that the user names, also internal ones.
        app.MapGet("/vulnerable/preview", async (string url, IHttpClientFactory factory) =>
            await factory.CreateClient().GetStringAsync(url));

        // 7- The fix: a list of allowed hosts, and a client that does not follow redirects.
        app.MapGet("/secure/preview", async (string url, IHttpClientFactory factory) =>
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var address)
                || address.Scheme is not ("http" or "https") // in production only https
                || !AllowedHosts.Contains(address.Authority))
            {
                return Results.BadRequest(new { Message = "This address is not allowed." });
            }

            var response = await factory.CreateClient("preview").GetAsync(address);
            return response.IsSuccessStatusCode
                ? Results.Text(await response.Content.ReadAsStringAsync())
                : Results.BadRequest(new { Message = $"The other site answered {(int)response.StatusCode}." });
        });
    }
}
