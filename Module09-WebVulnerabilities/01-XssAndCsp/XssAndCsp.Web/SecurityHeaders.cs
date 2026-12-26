using System.Security.Cryptography;

namespace XssAndCsp.Web;

public static class SecurityHeaders
{
    public static void UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use(async (context, next) =>
        {
            // 4- A new random value for each response. Only scripts that carry it may run.
            var nonce = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            context.Items["nonce"] = nonce;

            var headers = context.Response.Headers;
            headers.ContentSecurityPolicy =
                "default-src 'self'; " +                // images, styles, fetch: only from our own site
                $"script-src 'self' 'nonce-{nonce}'; " + // scripts: our files, and inline scripts with the nonce
                "object-src 'none'; " +
                "base-uri 'self'; " +
                "form-action 'self'; " +                // forms cannot send data to another site
                "frame-ancestors 'none'";               // nobody may show our page inside a frame

            // 5- Three more headers that cost nothing.
            headers.XContentTypeOptions = "nosniff";                          // do not guess the type of a file
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";   // other sites see only our domain
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

            await next(context);
        });
}
