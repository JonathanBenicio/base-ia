using Microsoft.Extensions.Logging;
using AgentInvest.Application.Agents;

namespace AgentInvest.Application.Services;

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

    public async Task<string> ChatAsync(string userId, string message, string? sessionId = null, CancellationToken ct = default)
    {
        _logger.LogInformation("Chat request from user {0} (session: {1}): {2}", userId, sessionId ?? "new", message);

        try
        {
            var contextualMessage = $"[Contexto: userId={userId}] {message}";
            return await _orchestrator.ProcessMessageAsync(contextualMessage, sessionId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request for user {0}", userId);
            return "Desculpe, ocorreu um erro ao processar sua solicitação. Tente novamente.";
        }
    }

    public async IAsyncEnumerable<string> ChatStreamAsync(
        string userId, 
        string message, 
        string? sessionId = null,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        _logger.LogInformation("Stream chat request from user {0} (session: {1}): {2}", userId, sessionId ?? "new", message);

        var contextualMessage = $"[Contexto: userId={userId}] {message}";

        await foreach (var chunk in _orchestrator.ProcessMessageStreamAsync(contextualMessage, sessionId, ct))
        {
            yield return chunk;
        }
    }
}
