using Microsoft.AspNetCore.Mvc;

namespace OwaspTop10.Api;

// Every endpoint here has a security bug on purpose. Do not copy this file.
public static class VulnerableEndpoints
{
    public static void MapVulnerableEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/vulnerable");

        // 4- Broken object level authorization: nobody checks who owns the order.
        group.MapGet("/orders/{id:int}", (int id, ShopData data) =>
            data.Orders.FirstOrDefault(o => o.Id == id) is { } order
                ? Results.Ok(order)
                : Results.NotFound());

        // 6- Broken object property level authorization: the entity is the request and the response.
        group.MapPut("/me", ([FromHeader(Name = "X-User")] string userName, User input, ShopData data) =>
        {
            var user = data.Users.Single(u => u.Name == userName);
            user.DisplayName = input.DisplayName;
            user.Role = input.Role;
            return Results.Ok(user);
        });

        // 9- Unrestricted resource consumption: the caller decides how much work the server does.
        group.MapGet("/orders", ([FromHeader(Name = "X-User")] string userName, int take, ShopData data) =>
            data.Orders.Where(o => o.Owner == userName).Take(take));

        // 12- Mishandling of exceptional conditions: the exception goes to the caller.
        group.MapGet("/report", () =>
        {
            try
            {
                return Results.Ok(ReportService.Create());
            }
            catch (Exception ex)
            {
                return Results.Text(ex.ToString(), statusCode: 500);
            }
        });
    }
}
