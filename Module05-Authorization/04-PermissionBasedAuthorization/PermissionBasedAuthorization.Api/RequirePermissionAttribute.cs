using Microsoft.AspNetCore.Authorization;

namespace PermissionBasedAuthorization.Api;

// 3- An attribute that is also the requirement. No policy registration is needed for each permission.
public class RequirePermissionAttribute(string permission)
    : AuthorizeAttribute, IAuthorizationRequirement, IAuthorizationRequirementData
{
    public string Permission { get; } = permission;

    public IEnumerable<IAuthorizationRequirement> GetRequirements() => [this];
}
