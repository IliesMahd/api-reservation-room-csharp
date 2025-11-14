namespace RestApi.Middleware;

public class JwtMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtMiddleware> _logger;

    private static readonly string[] _publicPaths = new[]
    {
        "/api/auth/register",
        "/api/auth/login",
        "/swagger"
    };

    public JwtMiddleware(RequestDelegate next, ILogger<JwtMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? string.Empty;

        if (_publicPaths.Any(p => path.StartsWith(p)))
        {
            await _next(context);
            return;
        }

        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

        if (authHeader == null || !authHeader.StartsWith("Bearer "))
        {
            var tokenCookie = context.Request.Cookies["AccessToken"];

            if (string.IsNullOrEmpty(tokenCookie))
            {
                _logger.LogWarning("Tentative d'accès sans JWT sur {Path}", path);
            }
        }

        await _next(context);
    }
}
