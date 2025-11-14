using System.Security.Claims;
using RestApi.Entities;

namespace RestApi.Middleware;

public class AdminMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AdminMiddleware> _logger;

    private static readonly string[] _adminPaths = new[]
    {
        "/api/room"
    };

    public AdminMiddleware(RequestDelegate next, ILogger<AdminMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? string.Empty;

        if (_adminPaths.Any(p => path.StartsWith(p)))
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                Console.WriteLine("Vérification du rôle pour l'utilisateur...");
                Console.WriteLine($"Rôles de l'utilisateur : {string.Join(", ", context.User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value))}");
                var role = context.User.FindFirst(ClaimTypes.Role)?.Value;

                if (role != Roles.Admin)
                {
                    _logger.LogWarning("Tentative d'accès non autorisé à {Path} par l'utilisateur {UserId}",
                        path,
                        context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                }
            }
            else
            {
                _logger.LogWarning("Tentative d'accès non authentifié à {Path}", path);
            }
        }

        await _next(context);
    }
}
