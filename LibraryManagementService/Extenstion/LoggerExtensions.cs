using System.Security.Claims;

namespace LibraryManagementService.Extenstion;

public static class LoggerExtensions
{
    public static void LogUserInformation(
        this ILogger logger,
        HttpContext? httpContext,
        string message,
        params object?[] args)
    {
        var user = httpContext?.User;

        var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? "Anonymous";

        var username = user?.Identity?.Name ?? "Unknown";

        logger.LogInformation(
            "UserId: {UserId}, Username: {Username}. " + message,
            new object?[] { userId, username }.Concat(args).ToArray());
    }
}