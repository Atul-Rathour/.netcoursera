using System.Net;
using Microsoft.Extensions.Options;
using UserManagementAPI.Models;
using UserManagementAPI.Options;

namespace UserManagementAPI.Infrastructure;

/// <summary>
/// Validates <c>Authorization: Bearer &lt;token&gt;</c> for protected paths. Anonymous paths (e.g. Swagger) are skipped.
/// </summary>
public sealed class BearerTokenAuthenticationMiddleware(
    RequestDelegate next,
    IOptions<SecurityOptions> securityOptions,
    ILogger<BearerTokenAuthenticationMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var options = securityOptions.Value;

        if (!options.RequireAuthentication || IsAnonymousPath(context.Request.Path))
        {
            await next(context);
            return;
        }

        var authorizationHeader = context.Request.Headers.Authorization.ToString();
        if (!TryGetBearerToken(authorizationHeader, out var token))
        {
            logger.LogWarning(
                "Rejected {Method} {Path}: missing or malformed Authorization bearer token.",
                context.Request.Method,
                context.Request.Path);
            await WriteJsonError(context, HttpStatusCode.Unauthorized, "Unauthorized.");
            return;
        }

        var isValid = options.ValidBearerTokens.Exists(t =>
            string.Equals(t, token, StringComparison.Ordinal));

        if (!isValid)
        {
            logger.LogWarning(
                "Rejected {Method} {Path}: invalid bearer token.",
                context.Request.Method,
                context.Request.Path);
            await WriteJsonError(context, HttpStatusCode.Unauthorized, "Unauthorized.");
            return;
        }

        await next(context);
    }

    private static bool IsAnonymousPath(PathString path)
    {
        return path.StartsWithSegments("/swagger")
            || path.StartsWithSegments("/favicon.ico");
    }

    private static bool TryGetBearerToken(string? authorizationHeader, out string token)
    {
        token = string.Empty;
        if (string.IsNullOrWhiteSpace(authorizationHeader))
            return false;

        const string prefix = "Bearer ";
        if (!authorizationHeader.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return false;

        token = authorizationHeader[prefix.Length..].Trim();
        return token.Length > 0;
    }

    private static async Task WriteJsonError(HttpContext context, HttpStatusCode status, string message)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new ApiErrorResponse(message));
    }
}
