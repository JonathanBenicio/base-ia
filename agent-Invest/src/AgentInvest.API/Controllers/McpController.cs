using System.Text.Json;
using AgentInvest.Infrastructure.Mcp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgentInvest.API.Controllers;

/// <summary>
/// Controller para expor o servidor MCP via HTTP
/// Permite que clientes MCP (Claude, etc) se conectem via SSE ou HTTP
/// </summary>
[ApiController]
[Route("mcp")]
[EnableRateLimiting("mcp")]
public class McpController : ControllerBase
{
    private readonly McpServer _mcpServer;
    private readonly ILogger<McpController> _logger;

    public McpController(McpServer mcpServer, ILogger<McpController> logger)
    {
        _mcpServer = mcpServer;
        _logger = logger;
    }

    /// <summary>
    /// Lista todas as ferramentas MCP disponíveis
    /// </summary>
    [HttpGet("tools")]
    public IActionResult ListTools()
    {
        var tools = _mcpServer.ListTools();
        return Ok(tools);
    }

    /// <summary>
    /// Executa uma ferramenta MCP
    /// </summary>
    [HttpPost("tools/{toolName}")]
    public async Task<IActionResult> ExecuteTool(
        string toolName, 
        [FromBody] JsonElement arguments,
        CancellationToken ct)
    {
        _logger.LogInformation("MCP tool call: {Tool}", toolName);
        
        var result = await _mcpServer.ExecuteToolAsync(toolName, arguments);
        
        if (result.IsError)
            return BadRequest(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Endpoint MCP padrão (JSON-RPC style)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> HandleRequest([FromBody] McpRequest request, CancellationToken ct)
    {
        _logger.LogInformation("MCP request: {Method}", request.Method);

        return request.Method switch
        {
            "tools/list" => Ok(new McpResponse
            {
                Id = request.Id,
                Result = _mcpServer.ListTools()
            }),
            
            "tools/call" => Ok(new McpResponse
            {
                Id = request.Id,
                Result = await _mcpServer.ExecuteToolAsync(
                    request.Params?.GetProperty("name").GetString() ?? "",
                    request.Params?.GetProperty("arguments") ?? default)
            }),
            
            "initialize" => Ok(new McpResponse
            {
                Id = request.Id,
                Result = new
                {
                    protocolVersion = "2024-11-05",
                    serverInfo = new { name = "AgentInvest", version = "1.0.0" },
                    capabilities = new { tools = new { } }
                }
            }),
            
            _ => BadRequest(new McpResponse
            {
                Id = request.Id,
                Error = new { code = -32601, message = $"Method not found: {request.Method}" }
            })
        };
    }
}

public class McpRequest
{
    public string JsonRpc { get; set; } = "2.0";
    public string? Id { get; set; }
    public string Method { get; set; } = "";
    public JsonElement? Params { get; set; }
}

public class McpResponse
{
    public string JsonRpc { get; set; } = "2.0";
    public string? Id { get; set; }
    public object? Result { get; set; }
    public object? Error { get; set; }
}
