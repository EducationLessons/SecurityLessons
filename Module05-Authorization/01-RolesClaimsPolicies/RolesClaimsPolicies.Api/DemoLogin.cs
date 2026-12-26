using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace RolesClaimsPolicies.Api;

public static class DemoLogin
{
    // 1- Four users with different roles and departments. A role is a claim, too.
    private static readonly Dictionary<string, Claim[]> Users = new()
    {
        ["ali"] = [new(ClaimTypes.Role, "employee"), new("department", "finance")],
        ["ayse"] = [new(ClaimTypes.Role, "manager"), new("department", "finance")],
        ["veli"] = [new(ClaimTypes.Role, "manager"), new("department", "sales")],
        ["zeynep"] = [new(ClaimTypes.Role, "admin"), new("department", "it")]
    };

    public static void MapDemoLogin(this WebApplication app) =>
        app.MapPost("/login", (string name) => Users.TryGetValue(name, out var claims)
            ? Results.SignIn(new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, name), .. claims], CookieAuthenticationDefaults.AuthenticationScheme)))
            : Results.Unauthorized());
}
