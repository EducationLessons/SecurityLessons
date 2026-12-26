namespace SecurityPipeline.Api;

public static class MembersOnlyExtensions
{
    // 3- A middleware: it can stop the request (return) or pass it on (next).
    public static void UseMembersOnly(this WebApplication app, string path) =>
        app.Use(async (context, next) =>
        {
            if (context.Request.Path == path && context.User.Identity?.IsAuthenticated != true)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            await next(context);
        });
}
