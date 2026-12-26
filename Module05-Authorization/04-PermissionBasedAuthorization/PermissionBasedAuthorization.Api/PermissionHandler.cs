using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace PermissionBasedAuthorization.Api;

// 4- One handler for all permissions: look up what the roles of the user may do right now.
public class PermissionHandler(RolePermissions rolePermissions) : AuthorizationHandler<RequirePermissionAttribute>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RequirePermissionAttribute requirement)
    {
        var roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
        if (roles.Any(role => rolePermissions.Has(role, requirement.Permission)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
