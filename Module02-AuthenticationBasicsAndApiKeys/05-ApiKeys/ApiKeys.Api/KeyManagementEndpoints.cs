namespace ApiKeys.Api;

// Open to everybody to keep the lesson short. In a real app only an admin may call these endpoints.
public static class KeyManagementEndpoints
{
    public static void MapKeyManagementEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/keys");

        // 7- Create: the only response that has the key.
        group.MapPost("/", (string client, ApiKeyStore store) =>
        {
            var (key, record) = store.Create(client);
            return new { record.Id, Key = key, record.ExpiresAt };
        });

        // 8- What a thief would find in the database: hashes.
        group.MapGet("/", (ApiKeyStore store) => store.All());

        // 9- Rotate: create a new key and let the old one live a little longer, so the client has time to switch.
        group.MapPost("/{id}/rotate", (string id, ApiKeyStore store, TimeProvider time) =>
        {
            if (store.FindById(id) is not { IsRevoked: false } old)
            {
                return Results.NotFound();
            }

            old.ExpiresAt = time.GetUtcNow().AddHours(24);
            var (key, record) = store.Create(old.Client);
            return Results.Ok(new { record.Id, Key = key, OldKeyExpiresAt = old.ExpiresAt });
        });

        // 10- Revoke: the key stops working at once.
        group.MapDelete("/{id}", (string id, ApiKeyStore store) =>
        {
            if (store.FindById(id) is not { } record)
            {
                return Results.NotFound();
            }

            record.IsRevoked = true;
            return Results.NoContent();
        });
    }
}
