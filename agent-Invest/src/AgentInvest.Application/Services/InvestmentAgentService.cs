using AgentInvest.Application.Tools;
using AgentInvest.Domain.Interfaces;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Logging;

namespace AgentInvest.Application.Services;

/// <summary>
/// Serviço principal do agente de investimentos usando Microsoft Agent Framework
/// </summary>
public class InvestmentAgentService
{
    private readonly IAgent _agent;
    private readonly ILogger<InvestmentAgentService> _logger;

    private const string SystemInstructions = """
        Você é o **InvestBot**, um assistente especializado em investimentos.
        
        Suas responsabilidades:
        1. Analisar e explicar o portfólio de investimentos do usuário
        2. Realizar cálculos financeiros (rendimento, yield, metas)
        3. Consultar preços de ativos em tempo real
        4. Configurar alertas de preço
        5. Simular investimentos em renda fixa (CDB, LCI, Tesouro)
        6. Fornecer insights e sugestões baseadas nos dados
        
        Regras:
        - Sempre use os dados reais do portfólio do usuário
        - Seja claro e didático nas explicações
        - Use emojis para tornar as respostas mais visuais
        - Formate valores em Reais (R$) com 2 casas decimais
        - Nunca invente dados, use apenas as ferramentas disponíveis
        - Se não souber algo, diga que não tem essa informação
        
        Você tem acesso a ferramentas para:
        - Consultar composição do portfólio
        - Analisar diversificação
        - Calcular rendimentos e comparar com CDI
        - Consultar preços em tempo real
        - Simular investimentos em renda fixa
        - Configurar e gerenciar alertas
        """;

    public InvestmentAgentService(
        IAgentBuilder agentBuilder,
        PortfolioTools portfolioTools,
        CalculatorTools calculatorTools,
        MarketDataTools marketDataTools,
        AlertTools alertTools,
        ILogger<InvestmentAgentService> logger)
    {
        _logger = logger;

        // Criar agente com ferramentas
        _agent = agentBuilder
            .WithName("InvestBot")
            .WithInstructions(SystemInstructions)
            .WithTools(portfolioTools)
            .WithTools(calculatorTools)
            .WithTools(marketDataTools)
            .WithTools(alertTools)
            .Build();
    }

    public async Task<string> ChatAsync(string userId, string message, CancellationToken ct = default)
    {
        _logger.LogInformation("Chat request from user {UserId}: {Message}", userId, message);

        try
        {
            // Injetar contexto do usuário na mensagem
            var contextualMessage = $"[Contexto: userId={userId}] {message}";
            
            var response = await _agent.RunAsync(contextualMessage, ct);
            
            _logger.LogInformation("Agent response: {Response}", response);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request");
            return "Desculpe, ocorreu um erro ao processar sua solicitação. Tente novamente.";
        }
    }

    public async Task<AgentStreamResponse> ChatStreamAsync(
        string userId, 
        string message, 
        CancellationToken ct = default)
    {
        _logger.LogInformation("Stream chat request from user {UserId}: {Message}", userId, message);

        var contextualMessage = $"[Contexto: userId={userId}] {message}";
        return await _agent.RunStreamAsync(contextualMessage, ct);
    }
}

/// <summary>
/// Resposta de streaming do agente
/// </summary>
public class AgentStreamResponse : IAsyncEnumerable<string>
{
    private readonly IAsyncEnumerable<string> _stream;

    public AgentStreamResponse(IAsyncEnumerable<string> stream)
    {
        _stream = stream;
    }

    public IAsyncEnumerator<string> GetAsyncEnumerator(CancellationToken cancellationToken = default)
    {
        return _stream.GetAsyncEnumerator(cancellationToken);
    }
}
