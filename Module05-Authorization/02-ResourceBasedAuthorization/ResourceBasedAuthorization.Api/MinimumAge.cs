using Microsoft.AspNetCore.Authorization;

namespace ResourceBasedAuthorization.Api;

// 1- A requirement is only data: what do we ask for?
public record MinimumAgeRequirement(int Age) : IAuthorizationRequirement;

// 2- A handler is the code that checks it.
public class MinimumAgeHandler : AuthorizationHandler<MinimumAgeRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MinimumAgeRequirement requirement)
    {
        if (DateOnly.TryParse(context.User.FindFirst("birth_date")?.Value, out var birthDate)
            && birthDate.AddYears(requirement.Age) <= DateOnly.FromDateTime(DateTime.UtcNow))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask; // no Succeed means no access
    }
}
