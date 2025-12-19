namespace AgentInvest.API.Middleware;

/// <summary>
/// Middleware para estimar e logar tokens usados em respostas de chat.
/// Útil para controle de custos em aplicações de IA.
/// </summary>
public class TokenCounterMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenCounterMiddleware> _logger;

    private static readonly HashSet<string> ChatEndpoints = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/chat",
        "/api/chat/stream"
    };

    public TokenCounterMiddleware(RequestDelegate next, ILogger<TokenCounterMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Só processa endpoints de chat
        if (!ChatEndpoints.Any(e => path.StartsWith(e, StringComparison.OrdinalIgnoreCase)))
        {
            await _next(context);
            return;
        }

        // Streaming responses não podem ser contadas facilmente
        // Apenas processa respostas normais (não-streaming)
        if (path.Contains("/stream", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // Captura o body da resposta
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        // Lê a resposta
        responseBody.Seek(0, SeekOrigin.Begin);
        var responseText = await new StreamReader(responseBody).ReadToEndAsync();
        responseBody.Seek(0, SeekOrigin.Begin);

        // Estima tokens (regra simples: ~4 chars = 1 token para inglês, ~2 chars para português)
        var estimatedTokens = (int)Math.Ceiling(responseText.Length / 3.0);

        _logger.LogInformation(
            "Chat response: ~{Tokens} estimated tokens, {Bytes} bytes",
            estimatedTokens,
            responseText.Length);

        // Copia para o stream original
        await responseBody.CopyToAsync(originalBodyStream);
    }
}

/// <summary>
/// Extension methods para registrar o middleware.
/// </summary>
public static class TokenCounterMiddlewareExtensions
{
    public static IApplicationBuilder UseTokenCounter(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TokenCounterMiddleware>();
    }
}
