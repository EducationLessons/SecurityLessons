namespace KeycloakSetup.Setup;

// Each method creates one thing. You can do the same by hand in the admin console.
public class ShopRealm(KeycloakAdmin admin)
{
    public async Task CreateAsync()
    {
        // 3- Realm: a closed world with its own users, clients and keys. Never use the realm "master" for your app.
        await admin.PostAsync("/admin/realms", new { realm = "shop", enabled = true, accessTokenLifespan = 300 });

        // 4- Roles: groups of users in this realm.
        await admin.PostAsync("/admin/realms/shop/roles", new { name = "customer" });
        await admin.PostAsync("/admin/realms/shop/roles", new { name = "admin" });

        // 5- A user with a password and a role.
        await admin.PostAsync("/admin/realms/shop/users", new
        {
            username = "ali", firstName = "Ali", lastName = "Demo", email = "ali@example.com", emailVerified = true, enabled = true,
            credentials = new[] { new { type = "password", value = "demo-password", temporary = false } }
        });
        var userId = await admin.FindIdAsync("/admin/realms/shop/users?exact=true&username=ali", "username", "ali");
        var role = await admin.GetAsync("/admin/realms/shop/roles/customer");
        await admin.PostAsync($"/admin/realms/shop/users/{userId}/role-mappings/realm", new[] { role });

        // 6- Client scope with a mapper: whoever gets the scope "orders.read" also gets "orders-api" as audience.
        await admin.PostAsync("/admin/realms/shop/client-scopes", new
        {
            name = "orders.read",
            protocol = "openid-connect",
            attributes = new Dictionary<string, string> { ["include.in.token.scope"] = "true" },
            protocolMappers = new[]
            {
                new
                {
                    name = "orders-api audience",
                    protocol = "openid-connect",
                    protocolMapper = "oidc-audience-mapper",
                    config = new Dictionary<string, string>
                    {
                        ["included.custom.audience"] = "orders-api",
                        ["access.token.claim"] = "true"
                    }
                }
            }
        });

        // 7- Client: an app that may ask for tokens. Here: a web app with login, a secret and one allowed return address.
        await admin.PostAsync("/admin/realms/shop/clients", new
        {
            clientId = "shop-web",
            secret = "demo-secret-shop-web",
            standardFlowEnabled = true,
            directAccessGrantsEnabled = true, // only so that this lesson can get a token without a browser
            redirectUris = new[] { "https://localhost:7605/signin-oidc" },
            attributes = new Dictionary<string, string> { ["pkce.code.challenge.method"] = "S256" }
        });

        // 8- Allow the client to ask for the scope. Optional: it gets the scope only when it asks.
        var clientId = await admin.FindIdAsync("/admin/realms/shop/clients?clientId=shop-web", "clientId", "shop-web");
        var scopeId = await admin.FindIdAsync("/admin/realms/shop/client-scopes", "name", "orders.read");
        await admin.PutAsync($"/admin/realms/shop/clients/{clientId}/optional-client-scopes/{scopeId}");
    }
}
