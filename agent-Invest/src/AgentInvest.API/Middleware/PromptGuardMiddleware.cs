using System.Text.Json;
using Prometheus;
using AgentInvest.Application.Security;
using AgentInvest.Application.Observability;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AgentInvest.API.Middleware;

/// <summary>
/// Middleware para proteção contra prompt injection e validação de conteúdo.
/// </summary>
public class PromptGuardMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PromptGuardMiddleware> _logger;

    // Endpoints que devem ser protegidos
    private static readonly HashSet<string> ProtectedEndpoints = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/chat",
        "/api/chat/stream",
        "/mcp/tools",
        "/mcp"
    };

    public PromptGuardMiddleware(RequestDelegate next, ILogger<PromptGuardMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ContentModerator moderator)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Só processa endpoints protegidos
        if (!IsProtectedEndpoint(path))
        {
            await _next(context);
            return;
        }

        // Só processa POST/PUT com body
        if (context.Request.Method is not ("POST" or "PUT"))
        {
            await _next(context);
            return;
        }

        // Lê o body da requisição
        context.Request.EnableBuffering();
        
        using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        context.Request.Body.Position = 0;

        if (string.IsNullOrWhiteSpace(body))
        {
            await _next(context);
            return;
        }

        // Extrai o conteúdo da mensagem do JSON
        var messageContent = ExtractMessageContent(body);
        
        if (string.IsNullOrWhiteSpace(messageContent))
        {
            await _next(context);
            return;
        }

        // Modera o conteúdo
        var result = moderator.Moderate(messageContent);

        if (!result.IsAllowed)
        {
            _logger.LogWarning(
                "Request blocked by PromptGuard. Path: {Path}, IP: {IP}, Reason: {Reason}",
                path,
                context.Connection.RemoteIpAddress,
                result.Reason);

            // Incrementa métrica do Prometheus
            LlmMetrics.SecurityBlocksTotal.WithLabels(result.Reason ?? "unknown").Inc();

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";
            
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Request blocked by security filter",
                message = result.Reason,
                code = "CONTENT_BLOCKED"
            });
            
            return;
        }

        // Log de avisos (não bloqueia)
        if (result.Warnings.Count > 0)
        {
            _logger.LogInformation(
                "PromptGuard warnings for {Path}: {Warnings}",
                path,
                string.Join(", ", result.Warnings));
        }

        await _next(context);
    }

    private static bool IsProtectedEndpoint(string path)
    {
        return ProtectedEndpoints.Any(endpoint => 
            path.StartsWith(endpoint, StringComparison.OrdinalIgnoreCase));
    }

    private static string? ExtractMessageContent(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            // Tenta encontrar campo "message" ou "content"
            if (root.TryGetProperty("message", out var messageElement))
            {
                return messageElement.GetString();
            }

            if (root.TryGetProperty("content", out var contentElement))
            {
                return contentElement.GetString();
            }

            // Para MCP, tenta extrair de params.arguments
            if (root.TryGetProperty("params", out var paramsElement))
            {
                if (paramsElement.TryGetProperty("arguments", out var argsElement))
                {
                    return argsElement.GetRawText();
                }
            }

            return null;
        }
        catch
        {
            return body; // Se não for JSON válido, modera o body inteiro
        }
    }
}

/// <summary>
/// Extension methods para registrar o middleware.
/// </summary>
public static class PromptGuardMiddlewareExtensions
{
    public static IApplicationBuilder UsePromptGuard(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<PromptGuardMiddleware>();
    }
}
