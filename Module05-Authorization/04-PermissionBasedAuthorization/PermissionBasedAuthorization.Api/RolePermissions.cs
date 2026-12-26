using System.Collections.Concurrent;

namespace PermissionBasedAuthorization.Api;

// 1- All permissions of the app. The name says the thing and the action.
public static class Permissions
{
    public const string OrdersRead = "orders:read";
    public const string OrdersRefund = "orders:refund";
    public const string RolesManage = "roles:manage";
}

// 2- Which role has which permissions. In memory here; a table in a real app.
public class RolePermissions
{
    private readonly ConcurrentDictionary<string, string[]> _map = new()
    {
        ["support"] = [Permissions.OrdersRead],
        ["manager"] = [Permissions.OrdersRead, Permissions.OrdersRefund],
        ["admin"] = [Permissions.RolesManage]
    };

    public bool Has(string role, string permission) =>
        _map.TryGetValue(role, out var permissions) && permissions.Contains(permission);

    public void Set(string role, string[] permissions) => _map[role] = permissions;
}
