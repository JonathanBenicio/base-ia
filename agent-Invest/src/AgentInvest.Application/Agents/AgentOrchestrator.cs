using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using AgentInvest.Application.Tools;
using AgentInvest.Application.Observability;
using AgentInvest.Domain.Interfaces;

namespace AgentInvest.Application.Agents
{
  /// <summary>
  /// Orquestrador de agentes usando Microsoft Agent Framework
  /// Roteia mensagens para o agente apropriado baseado no contexto
  /// </summary>
  public partial class AgentOrchestrator(
      IChatClient chatClient,
      ILogger<AgentOrchestrator> logger,
      AgentFactory agentFactory,
      PortfolioTools portfolioTools,
      MarketDataTools marketDataTools,
      AlertTools alertTools,
      RagTools ragTools,
      ILangfuseService? langfuseService = null,
      IChatHistoryService? chatHistoryService = null)
  {
    private readonly IChatClient _chatClient = chatClient;
    private readonly ILogger<AgentOrchestrator> _logger = logger;
    private readonly AgentFactory _agentFactory = agentFactory;
    private readonly PortfolioTools _portfolioTools = portfolioTools;
    private readonly MarketDataTools _marketDataTools = marketDataTools;
    private readonly AlertTools _alertTools = alertTools;
    private readonly RagTools _ragTools = ragTools;
    private readonly ILangfuseService? _langfuseService = langfuseService;
    private readonly IChatHistoryService? _chatHistoryService = chatHistoryService;
    private readonly string _modelName = "llama3.1";

    // Cache de agentes
    private AIAgent? _portfolioAgent;
    private AIAgent? _calculatorAgent;
    private AIAgent? _marketDataAgent;
    private AIAgent? _alertAgent;
    private AIAgent? _documentAgent;

    private AIAgent PortfolioAgent => _portfolioAgent ??= _agentFactory.CreatePortfolioAnalyst(_portfolioTools);
    private AIAgent CalculatorAgent => _calculatorAgent ??= _agentFactory.CreateCalculator();
    private AIAgent MarketDataAgent => _marketDataAgent ??= _agentFactory.CreateMarketData(_marketDataTools);
    private AIAgent AlertAgent => _alertAgent ??= _agentFactory.CreateAlertManager(_alertTools);
    private AIAgent DocumentAgent => _documentAgent ??= _agentFactory.CreateDocumentAgent(_ragTools);

    /// <summary>
    /// Processa uma mensagem do usuário, roteando para o agente apropriado
    /// </summary>
    public async Task<string> ProcessMessageAsync(
        string userMessage,
        string? sessionId = null,
        CancellationToken ct = default)
    {
      _logger.LogInformation("Orchestrator processing message: {Message}", userMessage);

      // Incrementa conexões ativas e contadores
      LlmMetrics.ActiveChatConnections.Inc();
      LlmMetrics.ChatRequestsTotal.Inc();

      System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
      using LlmMetricsHelper metrics = LlmMetricsHelper.MeasureLlmRequest(_modelName);

      // Cria trace no LangFuse
      string userId = ExtractUserId(userMessage);
      sessionId ??= Guid.NewGuid().ToString("N")[..8];
      string traceId = _langfuseService != null
              ? await _langfuseService.CreateTraceAsync(userId, sessionId, "chat-request")
              : "";

      try
      {
        // Recupera histórico da sessão
        IReadOnlyList<ChatHistoryMessage> history = _chatHistoryService != null
            ? await _chatHistoryService.GetHistoryAsync(sessionId, ct)
            : [];

        // Salva a mensagem do usuário no histórico
        if (_chatHistoryService != null)
        {
          await _chatHistoryService.AddMessageAsync(sessionId, "user", userMessage, ct);
        }

        // Decidir qual agente usar baseado na mensagem (com contexto do histórico)
        AIAgent selectedAgent = await SelectAgentAsync(userMessage, history, ct);

        _logger.LogInformation("Selected agent: {AgentName}", selectedAgent.Name);

        // Registra evento de seleção de agente no LangFuse
        if (_langfuseService != null)
        {
          await _langfuseService.RecordEventAsync(traceId, "agent-selected", new { agent = selectedAgent.Name });
        }

        // Cria span para a execução do agente
        string spanId = _langfuseService != null
            ? await _langfuseService.CreateSpanAsync(traceId, $"agent:{selectedAgent.Name}", new { prompt = userMessage })
            : "";

        // Construir mensagem com histórico para o agente
        string messageWithHistory = BuildMessageWithHistory(userMessage, history);

        // Executar o agente selecionado
        AgentRunResponse response = await selectedAgent.RunAsync(messageWithHistory, cancellationToken: ct);

        // Salva a resposta do assistente no histórico
        if (_chatHistoryService != null && !string.IsNullOrEmpty(response.Text))
        {
          await _chatHistoryService.AddMessageAsync(sessionId, "assistant", response.Text, ct);
        }

        // Finaliza span
        if (_langfuseService != null)
        {
          await _langfuseService.EndSpanAsync(spanId, new { response = response.Text }, "success");
        }

        // Registra sucesso
        metrics.RecordSuccess();

        // Estima tokens (aproximação: 1 token ≈ 4 caracteres)
        int promptTokens = messageWithHistory.Length / 4;
        int completionTokens = (response.Text?.Length ?? 0) / 4;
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
        string? sessionId = null,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
      _logger.LogInformation("Orchestrator processing stream message: {Message}", userMessage);

      // Incrementa conexões ativas
      LlmMetrics.ActiveChatConnections.Inc();
      LlmMetrics.ChatRequestsTotal.Inc();

      System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
      using LlmMetricsHelper metrics = LlmMetricsHelper.MeasureLlmRequest(_modelName);
      int totalChars = 0;

      // Cria trace no LangFuse
      string userId = ExtractUserId(userMessage);
      sessionId ??= Guid.NewGuid().ToString("N")[..8];
      string traceId = _langfuseService != null
              ? await _langfuseService.CreateTraceAsync(userId, sessionId, "chat-stream")
              : "";

      try
      {
        // Recupera histórico da sessão
        IReadOnlyList<ChatHistoryMessage> history = _chatHistoryService != null
            ? await _chatHistoryService.GetHistoryAsync(sessionId, ct)
            : [];

        // Salva a mensagem do usuário no histórico
        if (_chatHistoryService != null)
        {
          await _chatHistoryService.AddMessageAsync(sessionId, "user", userMessage, ct);
        }

        AIAgent selectedAgent = await SelectAgentAsync(userMessage, history, ct);

        _logger.LogInformation("Selected agent: {AgentName}", selectedAgent.Name);

        // Registra evento no LangFuse
        if (_langfuseService != null)
        {
          await _langfuseService.RecordEventAsync(traceId, "agent-selected", new { agent = selectedAgent.Name });
        }

        // Construir mensagem com histórico para o agente
        string messageWithHistory = BuildMessageWithHistory(userMessage, history);

        System.Text.StringBuilder responseBuilder = new();

        await foreach (AgentRunResponseUpdate chunk in selectedAgent.RunStreamingAsync(messageWithHistory, cancellationToken: ct))
        {
          if (!string.IsNullOrEmpty(chunk.Text))
          {
            totalChars += chunk.Text.Length;
            _ = responseBuilder.Append(chunk.Text);
            yield return chunk.Text;
          }
        }

        // Salva a resposta completa do assistente no histórico
        if (_chatHistoryService != null && responseBuilder.Length > 0)
        {
          await _chatHistoryService.AddMessageAsync(sessionId, "assistant", responseBuilder.ToString(), ct);
        }

        // Registra sucesso e tokens ao final do stream
        metrics.RecordSuccess();
        int promptTokens = messageWithHistory.Length / 4;
        int completionTokens = totalChars / 4;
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
    /// Constrói a mensagem incluindo o histórico de conversa
    /// </summary>
    private static string BuildMessageWithHistory(string currentMessage, IReadOnlyList<ChatHistoryMessage> history)
    {
      if (history.Count == 0)
      {
        return currentMessage;
      }

      System.Text.StringBuilder sb = new();
      _ = sb.AppendLine("[Histórico da conversa:]");

      foreach (ChatHistoryMessage msg in history)
      {
        string role = msg.Role == "user" ? "Usuário" : "Assistente";
        _ = sb.AppendLine($"{role}: {msg.Content}");
      }

      _ = sb.AppendLine();
      _ = sb.AppendLine("[Mensagem atual:]");
      _ = sb.Append(currentMessage);

      return sb.ToString();
    }

    /// <summary>
    /// Extrai o userId da mensagem (formato: [Contexto: userId=xxx])
    /// </summary>
    private static string ExtractUserId(string message)
    {
      System.Text.RegularExpressions.Match match = MyRegex().Match(message);
      return match.Success ? match.Groups[1].Value : "anonymous";
    }

    /// <summary>
    /// Seleciona o agente apropriado baseado na mensagem do usuário
    /// Usa o LLM para fazer a classificação
    /// </summary>
    private async Task<AIAgent> SelectAgentAsync(string userMessage, IReadOnlyList<ChatHistoryMessage> history, CancellationToken ct)
    {
      string routingPrompt = $"""
            Você é um roteador de agentes. Analise a mensagem do usuário e decida qual agente especializado deve responder.

            Agentes disponíveis:
            1. **PortfolioAnalyst**: Para análise de portfólio, diversificação, composição, resumo de investimentos
            2. **Calculator**: Para cálculos financeiros, simulações, retornos, preço médio, comparações numéricas
            3. **MarketData**: Para cotações, preços atuais, histórico de preços, comparação de ativos
            4. **AlertManager**: Para criar, listar ou remover alertas de preço
            5. **DocumentAgent**: Para pesquisar em documentos e relatórios indexados

            Mensagem do usuário: "{userMessage}"

            Responda APENAS com o nome do agente (PortfolioAnalyst, Calculator, MarketData, AlertManager ou DocumentAgent).
            """;

      List<ChatMessage> messages =
      [
              new(ChatRole.System, routingPrompt)
          ];

      // Adiciona histórico como contexto para o roteador
      foreach (ChatHistoryMessage msg in history.TakeLast(6)) // Últimas 3 interações
      {
        ChatRole role = msg.Role == "user" ? ChatRole.User : ChatRole.Assistant;
        messages.Add(new ChatMessage(role, msg.Content));
      }

      // Adiciona a mensagem atual
      messages.Add(new ChatMessage(ChatRole.User, userMessage));

      try
      {
        ChatResponse response = await _chatClient.GetResponseAsync(messages, cancellationToken: ct);
        string agentName = response.Text?.Trim() ?? "";

        _logger.LogInformation("Routing decision: {AgentName}", agentName);

        return agentName.ToLowerInvariant() switch
        {
          var name when name.Contains("portfolio") => PortfolioAgent,
          var name when name.Contains("calculator") => CalculatorAgent,
          var name when name.Contains("market") => MarketDataAgent,
          var name when name.Contains("alert") => AlertAgent,
          var name when name.Contains("document") => DocumentAgent,
          _ => PortfolioAgent // Default para portfolio
        };
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error selecting agent, defaulting to PortfolioAnalyst");
        return PortfolioAgent;
      }
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"userId=([^\]\s]+)")]
    private static partial System.Text.RegularExpressions.Regex MyRegex();
  }
}
