using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using AgentInvest.Application.Tools;
using AgentInvest.Application.Observability;

namespace AgentInvest.Application.Agents;

/// <summary>
/// Orquestrador de agentes usando Microsoft Agent Framework
/// Roteia mensagens para o agente apropriado baseado no contexto
/// </summary>
public class AgentOrchestrator
{
    private readonly IChatClient _chatClient;
    private readonly ILogger<AgentOrchestrator> _logger;
    private readonly AgentFactory _agentFactory;
    private readonly PortfolioTools _portfolioTools;
    private readonly MarketDataTools _marketDataTools;
    private readonly AlertTools _alertTools;
    private readonly ILangfuseService? _langfuseService;
    private readonly string _modelName;

    // Cache de agentes
    private AIAgent? _portfolioAgent;
    private AIAgent? _calculatorAgent;
    private AIAgent? _marketDataAgent;
    private AIAgent? _alertAgent;

    public AgentOrchestrator(
        IChatClient chatClient,
        ILogger<AgentOrchestrator> logger,
        AgentFactory agentFactory,
        PortfolioTools portfolioTools,
        MarketDataTools marketDataTools,
        AlertTools alertTools,
        ILangfuseService? langfuseService = null)
    {
        _chatClient = chatClient;
        _logger = logger;
        _agentFactory = agentFactory;
        _portfolioTools = portfolioTools;
        _marketDataTools = marketDataTools;
        _alertTools = alertTools;
        _langfuseService = langfuseService;
        _modelName = "llama3.1"; // TODO: Get from configuration
    }

    private AIAgent PortfolioAgent => _portfolioAgent ??= _agentFactory.CreatePortfolioAnalyst(_portfolioTools);
    private AIAgent CalculatorAgent => _calculatorAgent ??= _agentFactory.CreateCalculator();
    private AIAgent MarketDataAgent => _marketDataAgent ??= _agentFactory.CreateMarketData(_marketDataTools);
    private AIAgent AlertAgent => _alertAgent ??= _agentFactory.CreateAlertManager(_alertTools);

    /// <summary>
    /// Processa uma mensagem do usuário, roteando para o agente apropriado
    /// </summary>
    public async Task<string> ProcessMessageAsync(
        string userMessage,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Orchestrator processing message: {Message}", userMessage);

        // Incrementa conexões ativas e contadores
        LlmMetrics.ActiveChatConnections.Inc();
        LlmMetrics.ChatRequestsTotal.Inc();

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        using var metrics = LlmMetricsHelper.MeasureLlmRequest(_modelName);

        // Cria trace no LangFuse
        var userId = ExtractUserId(userMessage);
        var sessionId = Guid.NewGuid().ToString("N")[..8];
        var traceId = _langfuseService != null
            ? await _langfuseService.CreateTraceAsync(userId, sessionId, "chat-request")
            : "";

        try
        {
            // Decidir qual agente usar baseado na mensagem
            var selectedAgent = await SelectAgentAsync(userMessage, ct);

            _logger.LogInformation("Selected agent: {AgentName}", selectedAgent.Name);

            // Registra evento de seleção de agente no LangFuse
            if (_langfuseService != null)
            {
                await _langfuseService.RecordEventAsync(traceId, "agent-selected", new { agent = selectedAgent.Name });
            }

            // Cria span para a execução do agente
            var spanId = _langfuseService != null
                ? await _langfuseService.CreateSpanAsync(traceId, $"agent:{selectedAgent.Name}", new { prompt = userMessage })
                : "";

            // Executar o agente selecionado
            var response = await selectedAgent.RunAsync(userMessage, cancellationToken: ct);

            // Finaliza span
            if (_langfuseService != null)
            {
                await _langfuseService.EndSpanAsync(spanId, new { response = response.Text }, "success");
            }

            // Registra sucesso
            metrics.RecordSuccess();

            // Estima tokens (aproximação: 1 token ≈ 4 caracteres)
            var promptTokens = userMessage.Length / 4;
            var completionTokens = (response.Text?.Length ?? 0) / 4;
            metrics.RecordTokens(promptTokens, completionTokens);

            // Registra geração no LangFuse
            stopwatch.Stop();
            if (_langfuseService != null)
            {
                await _langfuseService.RecordGenerationAsync(
                    traceId,
                    _modelName,
                    userMessage,
                    response.Text ?? "",
                    promptTokens,
                    completionTokens,
                    stopwatch.Elapsed.TotalMilliseconds);
            }

            return response.Text ?? "Não foi possível processar a solicitação.";
        }
        catch (Exception ex)
        {
            metrics.RecordError();
            _logger.LogError(ex, "Error processing message");

            // Registra erro no LangFuse
            if (_langfuseService != null)
            {
                await _langfuseService.RecordEventAsync(traceId, "error", new { message = ex.Message });
            }

            throw;
        }
        finally
        {
            LlmMetrics.ActiveChatConnections.Dec();
        }
    }

    /// <summary>
    /// Processa uma mensagem com streaming
    /// </summary>
    public async IAsyncEnumerable<string> ProcessMessageStreamAsync(
        string userMessage,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        _logger.LogInformation("Orchestrator processing stream message: {Message}", userMessage);

        // Incrementa conexões ativas
        LlmMetrics.ActiveChatConnections.Inc();
        LlmMetrics.ChatRequestsTotal.Inc();

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        using var metrics = LlmMetricsHelper.MeasureLlmRequest(_modelName);
        var totalChars = 0;

        // Cria trace no LangFuse
        var userId = ExtractUserId(userMessage);
        var sessionId = Guid.NewGuid().ToString("N")[..8];
        var traceId = _langfuseService != null
            ? await _langfuseService.CreateTraceAsync(userId, sessionId, "chat-stream")
            : "";

        try
        {
            var selectedAgent = await SelectAgentAsync(userMessage, ct);

            _logger.LogInformation("Selected agent: {AgentName}", selectedAgent.Name);

            // Registra evento no LangFuse
            if (_langfuseService != null)
            {
                await _langfuseService.RecordEventAsync(traceId, "agent-selected", new { agent = selectedAgent.Name });
            }

            var responseBuilder = new System.Text.StringBuilder();

            await foreach (var chunk in selectedAgent.RunStreamingAsync(userMessage, cancellationToken: ct))
            {
                if (!string.IsNullOrEmpty(chunk.Text))
                {
                    totalChars += chunk.Text.Length;
                    responseBuilder.Append(chunk.Text);
                    yield return chunk.Text;
                }
            }

            // Registra sucesso e tokens ao final do stream
            metrics.RecordSuccess();
            var promptTokens = userMessage.Length / 4;
            var completionTokens = totalChars / 4;
            metrics.RecordTokens(promptTokens, completionTokens);

            // Registra geração no LangFuse
            stopwatch.Stop();
            if (_langfuseService != null)
            {
                await _langfuseService.RecordGenerationAsync(
                    traceId,
                    _modelName,
                    userMessage,
                    responseBuilder.ToString(),
                    promptTokens,
                    completionTokens,
                    stopwatch.Elapsed.TotalMilliseconds);
            }
        }
        finally
        {
            LlmMetrics.ActiveChatConnections.Dec();
        }
    }

    /// <summary>
    /// Extrai o userId da mensagem (formato: [Contexto: userId=xxx])
    /// </summary>
    private static string ExtractUserId(string message)
    {
        var match = System.Text.RegularExpressions.Regex.Match(message, @"userId=([^\]\s]+)");
        return match.Success ? match.Groups[1].Value : "anonymous";
    }

    /// <summary>
    /// Seleciona o agente apropriado baseado na mensagem do usuário
    /// Usa o LLM para fazer a classificação
    /// </summary>
    private async Task<AIAgent> SelectAgentAsync(string userMessage, CancellationToken ct)
    {
        var routingPrompt = $"""
            Você é um roteador de agentes. Analise a mensagem do usuário e decida qual agente especializado deve responder.

            Agentes disponíveis:
            1. **PortfolioAnalyst**: Para análise de portfólio, diversificação, composição, resumo de investimentos
            2. **Calculator**: Para cálculos financeiros, simulações, retornos, preço médio, comparações numéricas
            3. **MarketData**: Para cotações, preços atuais, histórico de preços, comparação de ativos
            4. **AlertManager**: Para criar, listar ou remover alertas de preço

            Mensagem do usuário: "{userMessage}"

            Responda APENAS com o nome do agente (PortfolioAnalyst, Calculator, MarketData ou AlertManager).
            """;

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, routingPrompt),
            // ChatRole.Assistant é utilizado para representar as mensagens enviadas pelo modelo, 
            // permitindo incluir histórico de conversa ou exemplos de "few-shot"
            new(ChatRole.User, userMessage)
        };

        try
        {
            var response = await _chatClient.GetResponseAsync(messages, cancellationToken: ct);
            var agentName = response.Text?.Trim() ?? "";

            _logger.LogInformation("Routing decision: {AgentName}", agentName);

            return agentName.ToLowerInvariant() switch
            {
                var name when name.Contains("portfolio") => PortfolioAgent,
                var name when name.Contains("calculator") => CalculatorAgent,
                var name when name.Contains("market") => MarketDataAgent,
                var name when name.Contains("alert") => AlertAgent,
                _ => PortfolioAgent // Default para portfolio
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error selecting agent, defaulting to PortfolioAnalyst");
            return PortfolioAgent;
        }
    }
}
