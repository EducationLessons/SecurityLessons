using Microsoft.AspNetCore.Authorization;

namespace SecurityApp.API.Authorization;

// ========================================================================
// APPROACH 1: Custom Authorization Handler (Example - Not Used Currently)
// ========================================================================
// This is a custom implementation showing how to create a reusable
// authorization handler for scope validation.
// Uncomment the handler registration in Program.cs to use this approach.
// ========================================================================

public class ScopeRequirement : IAuthorizationRequirement
{
    public string Scope { get; }

    public ScopeRequirement(string scope)
    {
        Scope = scope;
    }
}

public class ScopeAuthorizationHandler : AuthorizationHandler<ScopeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ScopeRequirement requirement)
    {
        var scopeClaims = context.User.FindAll("scope").Select(c => c.Value);

        if (scopeClaims.Contains(requirement.Scope))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

