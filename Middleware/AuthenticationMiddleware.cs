using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using UserManagementAPI.Configuration;

namespace UserManagementAPI.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly AuthenticationSettings _authSettings;
    private readonly ILogger<AuthenticationMiddleware> _logger;

    private static readonly HashSet<string> PublicPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/swagger",
        "/swagger/index.html",
        "/swagger/v1/swagger.json",
        "/favicon.ico"
    };

    public AuthenticationMiddleware(
        RequestDelegate next,
        IOptions<AuthenticationSettings> authSettings,
        ILogger<AuthenticationMiddleware> logger)
    {
        _next = next;
        _authSettings = authSettings.Value;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "/";

        if (IsPublicPath(path))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            _logger.LogWarning("Unauthorized request to {Method} {Path}: missing Authorization header", 
                context.Request.Method, path);
            await WriteUnauthorizedResponse(context, "Unauthorized. Missing authentication token.");
            return;
        }

        var token = ExtractBearerToken(authHeader.ToString());
        if (string.IsNullOrWhiteSpace(token) || !IsValidToken(token))
        {
            _logger.LogWarning("Unauthorized request to {Method} {Path}: invalid token", 
                context.Request.Method, path);
            await WriteUnauthorizedResponse(context, "Unauthorized. Invalid authentication token.");
            return;
        }

        await _next(context);
    }

    private bool IsValidToken(string token) =>
        !string.IsNullOrWhiteSpace(_authSettings.ApiToken) &&
        token.Equals(_authSettings.ApiToken, StringComparison.Ordinal);

    private static bool IsPublicPath(string path) =>
        PublicPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase));

    private static string? ExtractBearerToken(string authHeader)
    {
        const string bearerPrefix = "Bearer ";

        if (!authHeader.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return authHeader[bearerPrefix.Length..].Trim();
    }

    private static async Task WriteUnauthorizedResponse(HttpContext context, string error)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

        var payload = JsonSerializer.Serialize(new { error });
        await context.Response.WriteAsync(payload);
    }
}
