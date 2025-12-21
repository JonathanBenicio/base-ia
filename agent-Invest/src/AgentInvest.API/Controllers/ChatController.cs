using AgentInvest.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgentInvest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("chat")]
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
        var sessionId = request.SessionId ?? Guid.NewGuid().ToString("N")[..16];
        
        _logger.LogInformation("Chat request from {UserId} (session: {SessionId}): {Message}", 
            userId, sessionId, request.Message);
        
        var response = await _agentService.ChatAsync(userId, request.Message, sessionId, ct);
        
        return Ok(new ChatResponse(response, DateTime.UtcNow, sessionId));
    }

    /// <summary>
    /// Chat com streaming (Server-Sent Events)
    /// </summary>
    [HttpPost("stream")]
    public async Task StreamChat([FromBody] ChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            Response.StatusCode = 400;
            return;
        }

        var userId = request.UserId ?? "default-user";
        var sessionId = request.SessionId ?? Guid.NewGuid().ToString("N")[..16];
        
        _logger.LogInformation("Stream chat request from {UserId} (session: {SessionId}): {Message}", 
            userId, sessionId, request.Message);

        Response.ContentType = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";
        Response.Headers["X-Session-Id"] = sessionId;

        // ChatStreamAsync retorna IAsyncEnumerable<string> diretamente
        await foreach (var chunk in _agentService.ChatStreamAsync(userId, request.Message, sessionId, ct))
        {
            await Response.WriteAsync($"data: {chunk}\n\n", ct);
            await Response.Body.FlushAsync(ct);
        }

        await Response.WriteAsync("data: [DONE]\n\n", ct);
    }
}

public record ChatRequest(string Message, string? UserId = null, string? SessionId = null);
public record ChatResponse(string Message, DateTime Timestamp, string SessionId);
