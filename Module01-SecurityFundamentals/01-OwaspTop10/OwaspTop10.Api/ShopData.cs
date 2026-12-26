namespace OwaspTop10.Api;

public record Order(int Id, string Owner, decimal Total);

public class User
{
    public string Name { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Role { get; set; } = "customer";
    public string PasswordHash { get; set; } = "";
}

// 3- In-memory data, so the lesson needs no database.
public class ShopData
{
    // 1000 orders: odd ids belong to ali, even ids belong to veli.
    public List<Order> Orders { get; } = Enumerable.Range(1, 1000)
        .Select(id => new Order(id, id % 2 == 1 ? "ali" : "veli", id * 10))
        .ToList();

    public List<User> Users { get; } =
    [
        new() { Name = "ali", DisplayName = "Ali", PasswordHash = "hash-of-ali" },
        new() { Name = "veli", DisplayName = "Veli", PasswordHash = "hash-of-veli" }
    ];
}
