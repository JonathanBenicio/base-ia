using Prometheus;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace AgentInvest.Infrastructure.Observability;

/// <summary>
/// Métricas Prometheus para monitoramento de LLM e performance.
/// </summary>
public static class LlmMetrics
{
    // ===== Contadores =====
    
    /// <summary>
    /// Total de requisições ao LLM.
    /// </summary>
    public static readonly Counter LlmRequestsTotal = Metrics.CreateCounter(
        "agentinvest_llm_requests_total",
        "Total number of LLM requests",
        new CounterConfiguration
        {
            LabelNames = new[] { "model", "status" }
        });

    /// <summary>
    /// Total de tokens consumidos.
    /// </summary>
    public static readonly Counter LlmTokensTotal = Metrics.CreateCounter(
        "agentinvest_llm_tokens_total",
        "Total number of tokens consumed",
        new CounterConfiguration
        {
            LabelNames = new[] { "model", "type" } // type: prompt, completion
        });

    /// <summary>
    /// Total de requisições de chat.
    /// </summary>
    public static readonly Counter ChatRequestsTotal = Metrics.CreateCounter(
        "agentinvest_chat_requests_total",
        "Total number of chat requests",
        new CounterConfiguration
        {
            LabelNames = new[] { "status" }
        });

    /// <summary>
    /// Total de chamadas de tools/plugins.
    /// </summary>
    public static readonly Counter ToolCallsTotal = Metrics.CreateCounter(
        "agentinvest_tool_calls_total",
        "Total number of tool calls",
        new CounterConfiguration
        {
            LabelNames = new[] { "tool", "status" }
        });

    /// <summary>
    /// Total de hits/misses no cache.
    /// </summary>
    public static readonly Counter CacheOperationsTotal = Metrics.CreateCounter(
        "agentinvest_cache_operations_total",
        "Total number of cache operations",
        new CounterConfiguration
        {
            LabelNames = new[] { "operation", "result" } // operation: get,set,remove; result: hit,miss,error
        });

    /// <summary>
    /// Total de requisições bloqueadas por segurança.
    /// </summary>
    public static readonly Counter SecurityBlocksTotal = Metrics.CreateCounter(
        "agentinvest_security_blocks_total",
        "Total number of requests blocked by security",
        new CounterConfiguration
        {
            LabelNames = new[] { "reason" }
        });

    // ===== Histogramas =====
    
    /// <summary>
    /// Latência das requisições ao LLM.
    /// </summary>
    public static readonly Histogram LlmRequestDuration = Metrics.CreateHistogram(
        "agentinvest_llm_request_duration_seconds",
        "Duration of LLM requests in seconds",
        new HistogramConfiguration
        {
            LabelNames = new[] { "model" },
            Buckets = new[] { 0.1, 0.5, 1, 2, 5, 10, 30, 60 }
        });

    /// <summary>
    /// Latência das chamadas de tools.
    /// </summary>
    public static readonly Histogram ToolCallDuration = Metrics.CreateHistogram(
        "agentinvest_tool_call_duration_seconds",
        "Duration of tool calls in seconds",
        new HistogramConfiguration
        {
            LabelNames = new[] { "tool" },
            Buckets = new[] { 0.01, 0.05, 0.1, 0.5, 1, 5 }
        });

    /// <summary>
    /// Latência das operações de cache.
    /// </summary>
    public static readonly Histogram CacheDuration = Metrics.CreateHistogram(
        "agentinvest_cache_duration_seconds",
        "Duration of cache operations in seconds",
        new HistogramConfiguration
        {
            LabelNames = new[] { "operation" },
            Buckets = new[] { 0.001, 0.005, 0.01, 0.05, 0.1, 0.5 }
        });

    // ===== Gauges =====
    
    /// <summary>
    /// Conexões ativas de chat.
    /// </summary>
    public static readonly Gauge ActiveChatConnections = Metrics.CreateGauge(
        "agentinvest_active_chat_connections",
        "Number of active chat connections");

    /// <summary>
    /// Tamanho do portfólio em ativos.
    /// </summary>
    public static readonly Gauge PortfolioSize = Metrics.CreateGauge(
        "agentinvest_portfolio_assets_count",
        "Number of assets in portfolio",
        new GaugeConfiguration
        {
            LabelNames = new[] { "portfolio_id" }
        });
}

/// <summary>
/// Helper para medir duração de operações do LLM.
/// </summary>
public class LlmMetricsHelper : IDisposable
{
    private readonly Stopwatch _stopwatch;
    private readonly string _model;
    private readonly Action<string, double> _onComplete;
    private bool _disposed;

    private LlmMetricsHelper(string model, Action<string, double> onComplete)
    {
        _model = model;
        _onComplete = onComplete;
        _stopwatch = Stopwatch.StartNew();
    }

    public static LlmMetricsHelper MeasureLlmRequest(string model)
    {
        return new LlmMetricsHelper(model, (m, d) => 
            LlmMetrics.LlmRequestDuration.WithLabels(m).Observe(d));
    }

    public static LlmMetricsHelper MeasureToolCall(string tool)
    {
        return new LlmMetricsHelper(tool, (t, d) => 
            LlmMetrics.ToolCallDuration.WithLabels(t).Observe(d));
    }

    public void RecordSuccess()
    {
        LlmMetrics.LlmRequestsTotal.WithLabels(_model, "success").Inc();
    }

    public void RecordError()
    {
        LlmMetrics.LlmRequestsTotal.WithLabels(_model, "error").Inc();
    }

    public void RecordTokens(int promptTokens, int completionTokens)
    {
        LlmMetrics.LlmTokensTotal.WithLabels(_model, "prompt").Inc(promptTokens);
        LlmMetrics.LlmTokensTotal.WithLabels(_model, "completion").Inc(completionTokens);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        
        _stopwatch.Stop();
        _onComplete(_model, _stopwatch.Elapsed.TotalSeconds);
    }
}
