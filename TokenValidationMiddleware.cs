using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Threading.Tasks;

public class TokenValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenValidationMiddleware> _logger;

    public TokenValidationMiddleware(RequestDelegate next, ILogger<TokenValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Check for Authorization header
            if (!context.Request.Headers.TryGetValue("Authorization", out var token))
            {
                await WriteUnauthorizedResponse(context, "Missing Authorization header.");
                return;
            }

            // Example: simple validation (replace with JWT or custom logic)
            var tokenValue = token.ToString().Replace("Bearer ", "");
            if (string.IsNullOrEmpty(tokenValue) || !IsValidToken(tokenValue))
            {
                await WriteUnauthorizedResponse(context, "Invalid or expired token.");
                return;
            }

            // Continue pipeline if valid
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating token.");
            await WriteUnauthorizedResponse(context, "Token validation error.");
        }
    }

    private static bool IsValidToken(string token)
    {
        // Replace with real validation (JWT, database, etc.)
        return token == "my-secret-token"; 
    }

    private static async Task WriteUnauthorizedResponse(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";

        var errorResponse = new { error = message };
        var json = JsonSerializer.Serialize(errorResponse);

        await context.Response.WriteAsync(json);
    }
}

// Extension method to register middleware
public static class TokenValidationMiddlewareExtensions
{
    public static IApplicationBuilder UseTokenValidation(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TokenValidationMiddleware>();
    }
}
