using Microsoft.AspNetCore.Mvc;

namespace OwaspTop10.Api;

// 7- Separate types for the request and the response, instead of the User entity.
public record UpdateProfileRequest(string DisplayName);

public record ProfileResponse(string Name, string DisplayName, string Role);

public static class SecureEndpoints
{
    private const int MaxPageSize = 50;

    public static void MapSecureEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/secure");

        // 5- The owner is part of the query, so another user's order is simply not found.
        group.MapGet("/orders/{id:int}", (int id, [FromHeader(Name = "X-User")] string userName, ShopData data) =>
            data.Orders.FirstOrDefault(o => o.Id == id && o.Owner == userName) is { } order
                ? Results.Ok(order)
                : Results.NotFound());

        // 8- The request has only the editable field, the response has only the public fields.
        group.MapPut("/me", ([FromHeader(Name = "X-User")] string userName, UpdateProfileRequest input, ShopData data) =>
        {
            var user = data.Users.Single(u => u.Name == userName);
            user.DisplayName = input.DisplayName;
            return Results.Ok(new ProfileResponse(user.Name, user.DisplayName, user.Role));
        });

        // 10- The server sets the upper limit.
        group.MapGet("/orders", ([FromHeader(Name = "X-User")] string userName, int take, ShopData data) =>
            data.Orders.Where(o => o.Owner == userName).Take(Math.Clamp(take, 1, MaxPageSize)));

        // 13- No try/catch: UseExceptionHandler logs the exception and returns a plain 500.
        group.MapGet("/report", () => Results.Ok(ReportService.Create()));
    }
}
