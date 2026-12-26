namespace InjectionAndSsrf.Api;

public static class RedirectEndpoints
{
    public static void MapRedirectEndpoints(this WebApplication app)
    {
        // 8- The bug: after the login the user lands wherever the link says.
        app.MapGet("/vulnerable/after-login", (string returnUrl) => Results.Redirect(returnUrl));

        // 9- The fix: only addresses inside our own app. Everything else goes to the start page.
        app.MapGet("/secure/after-login", (string returnUrl) =>
            Results.LocalRedirect(Microsoft.AspNetCore.Http.HttpResults.RedirectHttpResult.IsLocalUrl(returnUrl) ? returnUrl : "/"));
    }
}
