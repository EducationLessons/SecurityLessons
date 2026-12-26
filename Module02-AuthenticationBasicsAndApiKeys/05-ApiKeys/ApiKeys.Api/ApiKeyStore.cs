using System.Security.Cryptography;
using System.Text;

namespace ApiKeys.Api;

// 1- What the server keeps: a hash and some facts about the key, never the key itself.
public class ApiKeyRecord
{
    public required string Id { get; init; }
    public required string Client { get; init; }
    public required string Hash { get; init; }
    public DateTimeOffset ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
}

// In memory for this lesson. A real app uses a database table with the same columns.
public class ApiKeyStore(TimeProvider time)
{
    private readonly List<ApiKeyRecord> _keys = [];

    // 2- The key has 32 random bytes. The caller sees it only this one time.
    public (string Key, ApiKeyRecord Record) Create(string client)
    {
        var key = "shop_" + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        var record = new ApiKeyRecord
        {
            Id = Guid.CreateVersion7().ToString("N"),
            Client = client,
            Hash = HashOf(key),
            ExpiresAt = time.GetUtcNow().AddDays(90)
        };
        lock (_keys) _keys.Add(record);
        return (key, record);
    }

    // 3- Hash the incoming key and look for the hash.
    public ApiKeyRecord? FindValid(string key)
    {
        var hash = HashOf(key);
        lock (_keys) return _keys.Find(k => k.Hash == hash && !k.IsRevoked && k.ExpiresAt > time.GetUtcNow());
    }

    public ApiKeyRecord? FindById(string id)
    {
        lock (_keys) return _keys.Find(k => k.Id == id);
    }

    public ApiKeyRecord[] All()
    {
        lock (_keys) return [.. _keys];
    }

    private static string HashOf(string key) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
}
