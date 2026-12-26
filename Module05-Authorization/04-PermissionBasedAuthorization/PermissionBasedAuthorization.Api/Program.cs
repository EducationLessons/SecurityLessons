using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using PermissionBasedAuthorization.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
builder.Services.AddAuthorization();
builder.Services.AddSingleton<RolePermissions>();
builder.Services.AddSingleton<IAuthorizationHandler, PermissionHandler>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

app.MapPost("/login", (string name, string role) => Results.SignIn(new ClaimsPrincipal(new ClaimsIdentity(
    [new Claim(ClaimTypes.Name, name), new Claim(ClaimTypes.Role, role)], CookieAuthenticationDefaults.AuthenticationScheme))));

// 5- The endpoint says what it does. It does not know any role.
app.MapGet("/orders", [RequirePermission(Permissions.OrdersRead)] () => new { Message = "List of orders" });
app.MapPost("/orders/{id:int}/refund", [RequirePermission(Permissions.OrdersRefund)] (int id) => new { Message = $"Order {id} refunded" });

// 6- An admin changes the permissions of a role while the app is running.
app.MapPut("/roles/{role}", [RequirePermission(Permissions.RolesManage)]
    (string role, string[] permissions, RolePermissions rolePermissions) =>
    {
        rolePermissions.Set(role, permissions);
        return new { role, permissions };
    });

app.Run();
