using AgentInvest.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgentInvest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly InvestmentAgentService _agentService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(
        InvestmentAgentService agentService,
        ILogger<ChatController> logger)
    {
        _agentService = agentService;
        _logger = logger;
    }

    /// <summary>
    /// Envia uma mensagem para o agente de investimentos
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Mensagem não pode ser vazia");

        var userId = request.UserId ?? "default-user";
        
        _logger.LogInformation("Chat request from {UserId}: {Message}", userId, request.Message);
        
        var response = await _agentService.ChatAsync(userId, request.Message, ct);
        
        return Ok(new ChatResponse
        {
            Message = response,
            Timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Limpa o histórico de conversa
    /// </summary>
    [HttpDelete("history")]
    public IActionResult ClearHistory()
    {
        _agentService.ClearHistory();
        return Ok(new { message = "Histórico limpo com sucesso" });
    }
}

public record ChatRequest(string Message, string? UserId = null);
public record ChatResponse(string Message, DateTime Timestamp);
