using System.Diagnostics;
using System.Security.Claims;

namespace RestApi.Middleware;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        var method = context.Request.Method;
        var path = context.Request.Path;
        var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Anonymous";
        var userEmail = context.User?.FindFirst(ClaimTypes.Email)?.Value ?? "N/A";

        try
        {
            _logger.LogInformation(
                "Requête entrante: {Method} {Path} | User: {UserId} ({UserEmail}) | Timestamp: {Timestamp}",
                method,
                path,
                userId,
                userEmail,
                DateTime.UtcNow
            );

            await _next(context);

            stopwatch.Stop();

            _logger.LogInformation(
                "Requête terminée: {Method} {Path} | StatusCode: {StatusCode} | Durée: {Duration}ms | User: {UserId}",
                method,
                path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                userId
            );
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(
                ex,
                "Erreur lors du traitement de la requête: {Method} {Path} | Durée: {Duration}ms | User: {UserId}",
                method,
                path,
                stopwatch.ElapsedMilliseconds,
                userId
            );

            throw;
        }
    }
}
