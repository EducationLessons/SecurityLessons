using System.Collections.Concurrent;

namespace InputValidation.Api;

// The entity: what we store.
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public bool IsAdmin { get; set; }
}

// In memory for this lesson. In a real app this is a database.
public class UserStore
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private int _lastId;

    public User Add(User user)
    {
        user.Id = Interlocked.Increment(ref _lastId);
        _users[user.Id] = user;
        return user;
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
        Task.FromResult(_users.Values.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));

    public User[] All() => [.. _users.Values.OrderBy(u => u.Id)];
}
