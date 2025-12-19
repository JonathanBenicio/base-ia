using System.Text.Json;
using AgentInvest.Application.Plugins;
using AgentInvest.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AgentInvest.Infrastructure.Mcp;

/// <summary>
/// Servidor MCP (Model Context Protocol) para expor ferramentas do Agent-Invest
/// Permite que clientes MCP (Claude, etc) usem as funcionalidades do agente
/// </summary>
public class McpServer
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<McpServer> _logger;

    public McpServer(IServiceProvider serviceProvider, ILogger<McpServer> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <summary>
    /// Lista todas as ferramentas disponíveis
    /// </summary>
    public static McpToolsResponse ListTools()
    {
        return new McpToolsResponse
        {
            Tools = new List<McpTool>
            {
                // Portfolio
                new McpTool
                {
                    Name = "portfolio_get",
                    Description = "Obtém a composição completa do portfólio de investimentos do usuário",
                    InputSchema = new { type = "object", properties = new { userId = new { type = "string" } } }
                },
                new McpTool
                {
                    Name = "portfolio_add_asset",
                    Description = "Adiciona um ativo ao portfólio",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            userId = new { type = "string" },
                            ticker = new { type = "string", description = "Código do ativo (ex: PETR4)" },
                            quantity = new { type = "number" },
                            price = new { type = "number", description = "Preço de compra" },
                            assetType = new { type = "string", @enum = new[] { "Stock", "Reit", "FixedIncome", "Treasury", "Crypto" } }
                        },
                        required = new[] { "ticker", "quantity", "price", "assetType" }
                    }
                },
                
                // Market Data
                new McpTool
                {
                    Name = "market_quote",
                    Description = "Consulta o preço atual de um ativo na bolsa",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new { ticker = new { type = "string" } },
                        required = new[] { "ticker" }
                    }
                },
                new McpTool
                {
                    Name = "market_quotes",
                    Description = "Consulta preços de múltiplos ativos",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new { tickers = new { type = "string", description = "Lista separada por vírgula" } },
                        required = new[] { "tickers" }
                    }
                },
                
                // Calculadora
                new McpTool
                {
                    Name = "calculate_return",
                    Description = "Calcula o retorno percentual de um investimento",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            buyPrice = new { type = "number" },
                            currentPrice = new { type = "number" }
                        },
                        required = new[] { "buyPrice", "currentPrice" }
                    }
                },
                new McpTool
                {
                    Name = "calculate_cdb",
                    Description = "Simula rendimento de CDB ou investimento atrelado ao CDI",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            principal = new { type = "number", description = "Valor investido" },
                            cdiPercent = new { type = "number", description = "% do CDI" },
                            days = new { type = "integer", description = "Prazo em dias" },
                            isTaxExempt = new { type = "boolean", description = "Isento de IR (LCI/LCA)" }
                        },
                        required = new[] { "principal", "cdiPercent", "days" }
                    }
                },
                new McpTool
                {
                    Name = "compare_fixed_income",
                    Description = "Compara diferentes opções de renda fixa",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            principal = new { type = "number" },
                            days = new { type = "integer" }
                        },
                        required = new[] { "principal", "days" }
                    }
                },
                
                // Alertas
                new McpTool
                {
                    Name = "alert_create",
                    Description = "Cria um alerta de preço para um ativo",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            userId = new { type = "string" },
                            ticker = new { type = "string" },
                            targetPrice = new { type = "number" },
                            condition = new { type = "string", @enum = new[] { "above", "below" } }
                        },
                        required = new[] { "ticker", "targetPrice", "condition" }
                    }
                },
                new McpTool
                {
                    Name = "alert_list",
                    Description = "Lista alertas ativos do usuário",
                    InputSchema = new { type = "object", properties = new { userId = new { type = "string" } } }
                }
            }
        };
    }

    /// <summary>
    /// Executa uma ferramenta
    /// </summary>
    public async Task<McpToolResult> ExecuteToolAsync(string toolName, JsonElement arguments)
    {
        _logger.LogInformation("Executing MCP tool: {Tool}", toolName);

        try
        {
            return toolName switch
            {
                "portfolio_get" or "get_portfolio" => await ExecutePortfolioGet(arguments),
                "portfolio_analyze" or "analyze_portfolio" => await ExecutePortfolioAnalyze(arguments),
                "portfolio_list" or "list_assets" or "list_portfolio_assets" => await ExecutePortfolioListAssets(arguments),
                "portfolio_add_asset" or "add_transaction" => await ExecutePortfolioAddAsset(arguments),
                "market_quote" or "get_current_price" => await ExecuteMarketQuote(arguments),
                "market_quotes" or "get_multiple_quotes" => await ExecuteMarketQuotes(arguments),
                "calculate_return" => ExecuteCalculateReturn(arguments),
                "calculate_cdb" => ExecuteCalculateCdb(arguments),
                "compare_fixed_income" => ExecuteCompareFixedIncome(arguments),
                "alert_create" or "set_price_alert" => await ExecuteCreateAlert(arguments),
                "alert_list" or "list_alerts" => await ExecuteListAlerts(arguments),
                "get_recommendations" => CreateTextResult("Funcionalidade de recomendações será implementada em breve."),
                _ => new McpToolResult { Content = new[] { new McpContent { Type = "text", Text = $"Tool '{toolName}' not found. Use 'tools/list' to see available tools." } } }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing tool {Tool}", toolName);
            return new McpToolResult
            {
                IsError = true,
                Content = new[] { new McpContent { Type = "text", Text = $"Error: {ex.Message}" } }
            };
        }
    }

    private async Task<McpToolResult> ExecutePortfolioGet(JsonElement args)
    {
        using var scope = _serviceProvider.CreateScope();
        var plugin = scope.ServiceProvider.GetRequiredService<PortfolioPlugin>();
        var userId = args.TryGetProperty("userId", out var u) ? u.GetString() ?? "default-user" : "default-user";
        var result = await plugin.GetPortfolioSummary(userId);
        return CreateTextResult(result);
    }

    private async Task<McpToolResult> ExecutePortfolioAnalyze(JsonElement args)
    {
        using var scope = _serviceProvider.CreateScope();
        var plugin = scope.ServiceProvider.GetRequiredService<PortfolioPlugin>();
        var userId = args.TryGetProperty("userId", out var u) ? u.GetString() ?? "default-user" : "default-user";
        var result = await plugin.AnalyzeDiversification(userId);
        return CreateTextResult(result);
    }

    private async Task<McpToolResult> ExecutePortfolioListAssets(JsonElement args)
    {
        using var scope = _serviceProvider.CreateScope();
        var plugin = scope.ServiceProvider.GetRequiredService<PortfolioPlugin>();
        var userId = args.TryGetProperty("userId", out var u) ? u.GetString() ?? "default-user" : "default-user";
        var assetType = args.TryGetProperty("assetType", out var t) ? t.GetString() : null;
        var result = await plugin.ListAssets(userId, assetType);
        return CreateTextResult(result);
    }

    private async Task<McpToolResult> ExecutePortfolioAddAsset(JsonElement args)
    {
        using var scope = _serviceProvider.CreateScope();
        var plugin = scope.ServiceProvider.GetRequiredService<PortfolioPlugin>();
        
        var userId = args.TryGetProperty("userId", out var u) ? u.GetString() ?? "default-user" : "default-user";
        var ticker = args.GetProperty("ticker").GetString()!;
        var quantity = args.GetProperty("quantity").GetDecimal();
        var price = args.GetProperty("price").GetDecimal();
        var assetType = args.TryGetProperty("assetType", out var t) ? t.GetString() ?? "Stock" : "Stock";

        var result = await plugin.AddAsset(userId, ticker, quantity, price, assetType);
        return CreateTextResult(result);
    }

    private async Task<McpToolResult> ExecuteMarketQuote(JsonElement args)
    {
        using var scope = _serviceProvider.CreateScope();
        var plugin = scope.ServiceProvider.GetRequiredService<MarketDataPlugin>();
        var ticker = args.GetProperty("ticker").GetString()!;
        var result = await plugin.GetCurrentPrice(ticker);
        return CreateTextResult(result);
    }

    private async Task<McpToolResult> ExecuteMarketQuotes(JsonElement args)
    {
        using var scope = _serviceProvider.CreateScope();
        var plugin = scope.ServiceProvider.GetRequiredService<MarketDataPlugin>();
        var tickers = args.GetProperty("tickers").GetString()!;
        var result = await plugin.GetMultipleQuotes(tickers);
        return CreateTextResult(result);
    }

    private McpToolResult ExecuteCalculateReturn(JsonElement args)
    {
        var buyPrice = args.GetProperty("buyPrice").GetDecimal();
        var currentPrice = args.GetProperty("currentPrice").GetDecimal();
        var result = CalculatorPlugin.CalculateReturn(buyPrice, currentPrice);
        return CreateTextResult($"Retorno: {result:N2}%");
    }

    private McpToolResult ExecuteCalculateCdb(JsonElement args)
    {
        var principal = args.GetProperty("principal").GetDecimal();
        var cdiPercent = args.GetProperty("cdiPercent").GetDecimal();
        var days = args.GetProperty("days").GetInt32();
        var isTaxExempt = args.TryGetProperty("isTaxExempt", out var t) && t.GetBoolean();
        var result = FixedIncomePlugin.CalculateCdbReturn(principal, cdiPercent, days, isTaxExempt);
        return CreateTextResult(result);
    }

    private McpToolResult ExecuteCompareFixedIncome(JsonElement args)
    {
        var principal = args.GetProperty("principal").GetDecimal();
        var days = args.GetProperty("days").GetInt32();
        var result = FixedIncomePlugin.CompareFixedIncomeOptions(principal, days);
        return CreateTextResult(result);
    }

    private async Task<McpToolResult> ExecuteCreateAlert(JsonElement args)
    {
        using var scope = _serviceProvider.CreateScope();
        var plugin = scope.ServiceProvider.GetRequiredService<AlertPlugin>();
        var userId = args.TryGetProperty("userId", out var u) ? u.GetString() ?? "default-user" : "default-user";
        var ticker = args.GetProperty("ticker").GetString()!;
        var targetPrice = args.GetProperty("targetPrice").GetDecimal();
        var condition = args.GetProperty("condition").GetString()!;
        var result = await plugin.SetPriceAlert(userId, ticker, targetPrice, condition);
        return CreateTextResult(result);
    }

    private async Task<McpToolResult> ExecuteListAlerts(JsonElement args)
    {
        using var scope = _serviceProvider.CreateScope();
        var plugin = scope.ServiceProvider.GetRequiredService<AlertPlugin>();
        var userId = args.TryGetProperty("userId", out var u) ? u.GetString() ?? "default-user" : "default-user";
        var result = await plugin.ListAlerts(userId);
        return CreateTextResult(result);
    }

    private static McpToolResult CreateTextResult(string text) => new()
    {
        Content = new[] { new McpContent { Type = "text", Text = text } }
    };
}

// DTOs MCP
public class McpToolsResponse
{
    public List<McpTool> Tools { get; set; } = new();
}

public class McpTool
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public object InputSchema { get; set; } = new();
}

public class McpToolResult
{
    public McpContent[] Content { get; set; } = Array.Empty<McpContent>();
    public bool IsError { get; set; }
}

public class McpContent
{
    public string Type { get; set; } = "text";
    public string Text { get; set; } = "";
}
