using System.Collections.Concurrent;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AgentInvest.Application.Observability;

/// <summary>
/// Serviço para integração com LangFuse - observabilidade e tracing de LLM
/// </summary>
public interface ILangfuseService
{
    /// <summary>
    /// Cria um novo trace para uma sessão de chat
    /// </summary>
    Task<string> CreateTraceAsync(string userId, string sessionId, string? name = null);

    /// <summary>
    /// Cria um span dentro de um trace existente
    /// </summary>
    Task<string> CreateSpanAsync(string traceId, string name, object? input = null);

    /// <summary>
    /// Finaliza um span com resultado
    /// </summary>
    Task EndSpanAsync(string spanId, object? output = null, string status = "success");

    /// <summary>
    /// Registra uma geração de LLM (chamada ao modelo)
    /// </summary>
    Task RecordGenerationAsync(
        string traceId,
        string model,
        string prompt,
        string completion,
        int promptTokens,
        int completionTokens,
        double durationMs);

    /// <summary>
    /// Registra um evento dentro de um trace
    /// </summary>
    Task RecordEventAsync(string traceId, string name, object? metadata = null);
}

/// <summary>
/// Implementação do serviço LangFuse usando a API REST
/// </summary>
public class LangfuseService : ILangfuseService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<LangfuseService> _logger;
    private readonly string _baseUrl;
    private readonly string _publicKey;
    private readonly string _secretKey;
    private readonly bool _isEnabled;
    private readonly ConcurrentDictionary<string, DateTime> _activeTraces = new();
    private readonly ConcurrentDictionary<string, DateTime> _activeSpans = new();

    public LangfuseService(IConfiguration configuration, ILogger<LangfuseService> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient("Langfuse");

        _baseUrl = configuration["Observability:LangFuse:BaseUrl"] ?? "http://localhost:3000";
        _publicKey = configuration["Observability:LangFuse:PublicKey"] ?? "";
        _secretKey = configuration["Observability:LangFuse:SecretKey"] ?? "";

        _isEnabled = !string.IsNullOrEmpty(_publicKey) && !string.IsNullOrEmpty(_secretKey);

        if (_isEnabled)
        {
            _httpClient.BaseAddress = new Uri(_baseUrl);
            var authBytes = System.Text.Encoding.UTF8.GetBytes($"{_publicKey}:{_secretKey}");
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));
            _logger.LogInformation("LangFuse integration enabled: {BaseUrl}", _baseUrl);
        }
        else
        {
            _logger.LogWarning("LangFuse integration disabled - PublicKey or SecretKey not configured");
        }
    }

    public async Task<string> CreateTraceAsync(string userId, string sessionId, string? name = null)
    {
        var traceId = Guid.NewGuid().ToString("N")[..16];

        if (!_isEnabled)
        {
            _logger.LogDebug("LangFuse disabled, skipping trace creation");
            return traceId;
        }

        try
        {
            var payload = new
            {
                id = traceId,
                name = name ?? "chat-session",
                userId,
                sessionId,
                timestamp = DateTime.UtcNow.ToString("o"),
                metadata = new { source = "AgentInvest" }
            };

            var response = await _httpClient.PostAsJsonAsync("/api/public/traces", payload);
            
            if (response.IsSuccessStatusCode)
            {
                _activeTraces[traceId] = DateTime.UtcNow;
                _logger.LogDebug("Created LangFuse trace: {TraceId}", traceId);
            }
            else
            {
                _logger.LogWarning("Failed to create LangFuse trace: {StatusCode}", response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating LangFuse trace");
        }

        return traceId;
    }

    public async Task<string> CreateSpanAsync(string traceId, string name, object? input = null)
    {
        var spanId = Guid.NewGuid().ToString("N")[..16];

        if (!_isEnabled)
        {
            return spanId;
        }

        try
        {
            var payload = new
            {
                id = spanId,
                traceId,
                name,
                startTime = DateTime.UtcNow.ToString("o"),
                input
            };

            var response = await _httpClient.PostAsJsonAsync("/api/public/spans", payload);
            
            if (response.IsSuccessStatusCode)
            {
                _activeSpans[spanId] = DateTime.UtcNow;
                _logger.LogDebug("Created LangFuse span: {SpanId} for trace {TraceId}", spanId, traceId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating LangFuse span");
        }

        return spanId;
    }

    public async Task EndSpanAsync(string spanId, object? output = null, string status = "success")
    {
        if (!_isEnabled || !_activeSpans.TryRemove(spanId, out var startTime))
        {
            return;
        }

        try
        {
            var payload = new
            {
                spanId,
                endTime = DateTime.UtcNow.ToString("o"),
                output,
                statusMessage = status
            };

            await _httpClient.PatchAsJsonAsync($"/api/public/spans/{spanId}", payload);
            _logger.LogDebug("Ended LangFuse span: {SpanId}", spanId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ending LangFuse span");
        }
    }

    public async Task RecordGenerationAsync(
        string traceId,
        string model,
        string prompt,
        string completion,
        int promptTokens,
        int completionTokens,
        double durationMs)
    {
        if (!_isEnabled)
        {
            return;
        }

        try
        {
            var payload = new
            {
                traceId,
                name = "llm-generation",
                model,
                startTime = DateTime.UtcNow.AddMilliseconds(-durationMs).ToString("o"),
                endTime = DateTime.UtcNow.ToString("o"),
                input = prompt,
                output = completion,
                usage = new
                {
                    promptTokens,
                    completionTokens,
                    totalTokens = promptTokens + completionTokens
                },
                metadata = new
                {
                    source = "AgentInvest",
                    durationMs
                }
            };

            var response = await _httpClient.PostAsJsonAsync("/api/public/generations", payload);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogDebug("Recorded LangFuse generation for trace {TraceId}", traceId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording LangFuse generation");
        }
    }

    public async Task RecordEventAsync(string traceId, string name, object? metadata = null)
    {
        if (!_isEnabled)
        {
            return;
        }

        try
        {
            var payload = new
            {
                traceId,
                name,
                timestamp = DateTime.UtcNow.ToString("o"),
                metadata
            };

            await _httpClient.PostAsJsonAsync("/api/public/events", payload);
            _logger.LogDebug("Recorded LangFuse event: {Name} for trace {TraceId}", name, traceId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording LangFuse event");
        }
    }
}
