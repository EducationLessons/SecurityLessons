namespace OAuthFlows.Web;

public static class OtherFlows
{
    public static void MapOtherFlows(this WebApplication app)
    {
        // 4- Client credentials: no user, no browser. The program logs in as itself.
        app.MapPost("/client-credentials", (Keycloak keycloak) => keycloak.PostAsync("token", new()
        {
            ["grant_type"] = "client_credentials",
            ["scope"] = "orders.read",
            ["client_id"] = "report-job",
            ["client_secret"] = "demo-secret-report-job"
        }));

        // 5- Device code, part 1: a TV asks for a code and shows it, together with an address, on its screen.
        app.MapPost("/device/start", (Keycloak keycloak) => keycloak.PostAsync("auth/device", new()
        {
            ["client_id"] = "tv-app",
            ["scope"] = "openid orders.read"
        }));

        // 6- Device code, part 2: the TV asks again and again, until the user has confirmed on the phone.
        app.MapPost("/device/poll", (string deviceCode, Keycloak keycloak) => keycloak.PostAsync("token", new()
        {
            ["grant_type"] = "urn:ietf:params:oauth:grant-type:device_code",
            ["device_code"] = deviceCode,
            ["client_id"] = "tv-app"
        }));
    }
}
