using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using AgentInvest.Application.Tools;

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
        AlertTools alertTools)
    {
        _chatClient = chatClient;
        _logger = logger;
        _agentFactory = agentFactory;
        _portfolioTools = portfolioTools;
        _marketDataTools = marketDataTools;
        _alertTools = alertTools;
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

        // Decidir qual agente usar baseado na mensagem
        var selectedAgent = await SelectAgentAsync(userMessage, ct);

        _logger.LogInformation("Selected agent: {AgentName}", selectedAgent.Name);

        // Executar o agente selecionado (sem thread, cria automaticamente)
        var response = await selectedAgent.RunAsync(userMessage, cancellationToken: ct);
        
        return response.Text ?? "Não foi possível processar a solicitação.";
    }

    /// <summary>
    /// Processa uma mensagem com streaming
    /// </summary>
    public async IAsyncEnumerable<string> ProcessMessageStreamAsync(
        string userMessage,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        _logger.LogInformation("Orchestrator processing stream message: {Message}", userMessage);

        var selectedAgent = await SelectAgentAsync(userMessage, ct);

        _logger.LogInformation("Selected agent: {AgentName}", selectedAgent.Name);

        await foreach (var chunk in selectedAgent.RunStreamingAsync(userMessage, cancellationToken: ct))
        {
            if (!string.IsNullOrEmpty(chunk.Text))
            {
                yield return chunk.Text;
            }
        }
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
