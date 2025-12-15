using AgentInvest.Application.Plugins;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace AgentInvest.Application.Services;

/// <summary>
/// Serviço principal do agente de investimentos
/// </summary>
public class InvestmentAgentService
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chatService;
    private readonly ILogger<InvestmentAgentService> _logger;
    private readonly ChatHistory _chatHistory;

    private const string SystemPrompt = """
        Você é um assistente especializado em investimentos chamado **InvestBot**.
        
        Suas responsabilidades:
        1. Analisar e explicar o portfólio de investimentos do usuário
        2. Realizar cálculos financeiros (rendimento, yield, metas)
        3. Consultar preços de ativos em tempo real
        4. Configurar alertas de preço
        5. Fornecer insights e sugestões baseadas nos dados
        
        Regras:
        - Sempre use os dados reais do portfólio do usuário
        - Seja claro e didático nas explicações
        - Use emojis para tornar as respostas mais visuais
        - Formate valores em Reais (R$) com 2 casas decimais
        - Nunca invente dados, use apenas as funções disponíveis
        - Se não souber algo, diga que não tem essa informação
        
        Você tem acesso às seguintes capacidades:
        - Consultar composição do portfólio
        - Analisar diversificação
        - Calcular rendimentos e comparar com CDI
        - Consultar preços em tempo real
        - Configurar e gerenciar alertas
        """;

    public InvestmentAgentService(
        Kernel kernel,
        PortfolioPlugin portfolioPlugin,
        CalculatorPlugin calculatorPlugin,
        MarketDataPlugin marketDataPlugin,
        AlertPlugin alertPlugin,
        ILogger<InvestmentAgentService> logger)
    {
        _kernel = kernel;
        _logger = logger;
        _chatHistory = new ChatHistory(SystemPrompt);

        // Registrar plugins
        _kernel.Plugins.AddFromObject(portfolioPlugin, "Portfolio");
        _kernel.Plugins.AddFromObject(calculatorPlugin, "Calculator");
        _kernel.Plugins.AddFromObject(marketDataPlugin, "MarketData");
        _kernel.Plugins.AddFromObject(alertPlugin, "Alert");

        _chatService = _kernel.GetRequiredService<IChatCompletionService>();
    }

    public async Task<string> ChatAsync(string userId, string message, CancellationToken ct = default)
    {
        _logger.LogInformation("Chat request from user {UserId}: {Message}", userId, message);

        // Adicionar contexto do usuário
        var userMessage = $"[UserId: {userId}] {message}";
        _chatHistory.AddUserMessage(userMessage);

        // Configurar para chamar funções automaticamente
        var settings = new OpenAIPromptExecutionSettings
        {
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
            Temperature = 0.7,
            MaxTokens = 2000
        };

        try
        {
            var response = await _chatService.GetChatMessageContentAsync(
                _chatHistory,
                settings,
                _kernel,
                ct);

            var responseText = response.Content ?? "Desculpe, não consegui processar sua solicitação.";
            
            _chatHistory.AddAssistantMessage(responseText);
            _logger.LogInformation("Agent response: {Response}", responseText);

            return responseText;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request");
            return "Desculpe, ocorreu um erro ao processar sua solicitação. Tente novamente.";
        }
    }

    public void ClearHistory()
    {
        _chatHistory.Clear();
        _chatHistory.AddSystemMessage(SystemPrompt);
    }
}
