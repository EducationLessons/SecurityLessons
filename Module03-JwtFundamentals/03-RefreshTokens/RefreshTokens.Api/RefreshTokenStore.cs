using System.Security.Cryptography;
using System.Text;

namespace RefreshTokens.Api;

// 2- A refresh token is not a JWT. It is a random value, and the server remembers its hash.
public class RefreshTokenStore
{
    private class Entry
    {
        public required string User { get; init; }
        public required Guid LoginId { get; init; } // all refresh tokens that come from the same login
        public required DateTime ExpiresAt { get; init; }
        public bool IsUsed { get; set; }
        public bool IsRevoked { get; set; }
    }

    private readonly Lock _lock = new();
    private readonly Dictionary<string, Entry> _entries = []; // in memory; use a database table in a real app

    public string Create(string user) => Add(user, Guid.NewGuid());

    // 3- Each refresh token works once. A second use means that somebody copied it.
    public (string User, string Token)? Exchange(string token)
    {
        lock (_lock)
        {
            if (!_entries.TryGetValue(HashOf(token), out var entry) || entry.IsRevoked || entry.ExpiresAt < DateTime.UtcNow)
            {
                return null;
            }

            if (entry.IsUsed)
            {
                RevokeLogin(token); // we cannot know who the thief is, so everybody logs in again
                return null;
            }

            entry.IsUsed = true;
            return (entry.User, Add(entry.User, entry.LoginId));
        }
    }

    public void RevokeLogin(string token)
    {
        lock (_lock)
        {
            if (_entries.TryGetValue(HashOf(token), out var entry))
            {
                foreach (var other in _entries.Values.Where(e => e.LoginId == entry.LoginId))
                {
                    other.IsRevoked = true;
                }
            }
        }
    }

    private string Add(string user, Guid loginId)
    {
        var token = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        lock (_lock)
        {
            _entries[HashOf(token)] = new Entry { User = user, LoginId = loginId, ExpiresAt = DateTime.UtcNow.AddDays(14) };
        }

        return token;
    }

    private static string HashOf(string token) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
