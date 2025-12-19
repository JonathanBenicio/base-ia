using Serilog.Context;

namespace AgentInvest.API.Middleware;

/// <summary>
/// Middleware para adicionar Correlation ID a cada requisição.
/// Facilita rastreamento de logs em sistemas distribuídos.
/// </summary>
public class RequestCorrelationMiddleware
{
    private readonly RequestDelegate _next;
    private const string CorrelationIdHeader = "X-Correlation-ID";

    public RequestCorrelationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Se não vier no header, gera um novo
        if (!context.Request.Headers.TryGetValue(CorrelationIdHeader, out var correlationId) 
            || string.IsNullOrEmpty(correlationId))
        {
            correlationId = Guid.NewGuid().ToString("N")[..8];
        }

        // Adiciona ao response header
        context.Response.Headers[CorrelationIdHeader] = correlationId!;

        // Adiciona ao contexto de log do Serilog
        using (LogContext.PushProperty("CorrelationId", correlationId.ToString()))
        {
            await _next(context);
        }
    }
}

/// <summary>
/// Extension methods para registrar o middleware.
/// </summary>
public static class RequestCorrelationMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestCorrelation(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestCorrelationMiddleware>();
    }
}
