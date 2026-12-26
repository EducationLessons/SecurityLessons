using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace JwtBearerWithKeycloak.Api;

// 4- Keycloak puts the roles into one JSON claim: "realm_access": { "roles": [ "admin", ... ] }.
//    ASP.NET Core wants one claim for each role.
public class KeycloakRolesTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var realmAccess = principal.FindFirstValue("realm_access");
        if (realmAccess is null || principal.HasClaim(c => c.Type == "role"))
        {
            return Task.FromResult(principal); // no roles, or already done: this method can run more than once
        }

        var roles = JsonElement.Parse(realmAccess).GetProperty("roles").EnumerateArray()
            .Select(role => new Claim("role", role.GetString()!));

        // The role type of the identity must be "role" as well, so that IsInRole finds the claims.
        var result = principal.Clone();
        ((ClaimsIdentity)result.Identity!).AddClaims(roles);
        return Task.FromResult(result);
    }
}
