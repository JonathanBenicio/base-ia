using Microsoft.Extensions.Logging;
using AgentInvest.Application.Agents;

namespace AgentInvest.Application.Services;

/// <summary>
/// Serviço principal do agente de investimentos usando Microsoft Agent Framework
/// Orquestra agentes especializados para diferentes tarefas
/// </summary>
public class InvestmentAgentService
{
    private readonly AgentOrchestrator _orchestrator;
    private readonly ILogger<InvestmentAgentService> _logger;

    public InvestmentAgentService(
        AgentOrchestrator orchestrator,
        ILogger<InvestmentAgentService> logger)
    {
        _orchestrator = orchestrator;
        _logger = logger;
    }

    /// <summary>
    /// Processa uma mensagem do usuário
    /// </summary>
    public async Task<string> ChatAsync(string userId, string message, CancellationToken ct = default)
    {
        _logger.LogInformation("Chat request from user {UserId}: {Message}", userId, message);

        try
        {
            // Adiciona contexto do usuário à mensagem
            var contextualMessage = $"[Contexto: userId={userId}] {message}";
            return await _orchestrator.ProcessMessageAsync(contextualMessage, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request for user {UserId}", userId);
            return "Desculpe, ocorreu um erro ao processar sua solicitação. Tente novamente.";
        }
    }

    /// <summary>
    /// Processa uma mensagem com streaming
    /// </summary>
    public async IAsyncEnumerable<string> ChatStreamAsync(
        string userId, 
        string message, 
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        _logger.LogInformation("Stream chat request from user {UserId}: {Message}", userId, message);

        var contextualMessage = $"[Contexto: userId={userId}] {message}";

        await foreach (var chunk in _orchestrator.ProcessMessageStreamAsync(contextualMessage, ct))
        {
            yield return chunk;
        }
    }
}
