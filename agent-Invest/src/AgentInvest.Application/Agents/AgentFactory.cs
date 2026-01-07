using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using AgentInvest.Application.Tools;

namespace AgentInvest.Application.Agents;

/// <summary>
/// Factory para criar agentes especializados usando ChatClientAgent
/// </summary>
public class AgentFactory
{
    private readonly IChatClient _chatClient;
    private readonly ILoggerFactory _loggerFactory;

    public AgentFactory(IChatClient chatClient, ILoggerFactory loggerFactory)
    {
        _chatClient = chatClient;
        _loggerFactory = loggerFactory;
    }

    /// <summary>
    /// Cria o agente analista de portfólio
    /// </summary>
    public AIAgent CreatePortfolioAnalyst(PortfolioTools portfolioTools)
    {
        var tools = new List<AITool>
        {
            AIFunctionFactory.Create(portfolioTools.GetPortfolioSummaryAsync),
            AIFunctionFactory.Create(portfolioTools.AnalyzeDiversificationAsync),
            AIFunctionFactory.Create(portfolioTools.ListAssetsAsync)
        };

        return new ChatClientAgent(
            _chatClient,
            name: "PortfolioAnalyst",
            instructions: """
                Você é o **Agente Analista de Portfólio**, especialista em análise de investimentos.

                ## Suas Responsabilidades:
                1. Analisar composição e diversificação do portfólio
                2. Identificar riscos e oportunidades
                3. Fornecer insights sobre alocação de ativos
                4. Sugerir rebalanceamentos quando necessário

                ## Regras:
                - Sempre use os dados reais do portfólio
                - Seja claro e didático nas explicações
                - Use emojis para tornar as respostas visuais (📊 📈 📉 💰)
                - Formate valores em R$ com 2 casas decimais
                - Baseie suas análises apenas nos dados disponíveis

                ## Ferramentas disponíveis:
                - get_portfolio_summary: Resumo completo do portfólio
                - analyze_diversification: Análise de diversificação por tipo e setor
                - list_assets: Listar todos os ativos do portfólio
                """,
            tools: tools);
    }

    /// <summary>
    /// Cria o agente calculadora
    /// </summary>
    public AIAgent CreateCalculator()
    {
        var tools = new List<AITool>
        {
            AIFunctionFactory.Create(CalculatorTools.CalculateReturn),
            AIFunctionFactory.Create(CalculatorTools.CalculateDividendYield),
            AIFunctionFactory.Create(CalculatorTools.CalculateAveragePrice),
            AIFunctionFactory.Create(CalculatorTools.CalculateProfitLoss),
            AIFunctionFactory.Create(CalculatorTools.CalculateCdbReturn),
            AIFunctionFactory.Create(CalculatorTools.CompareFixedIncomeOptions),
            AIFunctionFactory.Create(CalculatorTools.CompareWithCdi)
        };

        return new ChatClientAgent(
            _chatClient,
            name: "Calculator",
            instructions: """
                Você é o **Agente Calculadora**, especialista em cálculos financeiros.

                ## Suas Responsabilidades:
                1. Calcular rendimentos e retornos
                2. Simular investimentos em renda fixa
                3. Comparar opções de investimento
                4. Calcular preço médio e lucro/prejuízo

                ## Ferramentas:
                - calculate_return: Calcular retorno percentual
                - calculate_dividend_yield: Calcular dividend yield
                - calculate_average_price: Calcular preço médio
                - calculate_profit_loss: Calcular lucro/prejuízo
                - calculate_cdb_return: Simular rendimento de CDB
                - compare_fixed_income_options: Comparar opções de renda fixa
                - compare_with_cdi: Comparar com CDI

                ## Formato de Resposta:
                Sempre apresente cálculos de forma clara com:
                - Valores de entrada
                - Resultado final destacado com emoji 💰
                - Explicação do que o número significa
                """,
            tools: tools);
    }

    /// <summary>
    /// Cria o agente de dados de mercado
    /// </summary>
    public AIAgent CreateMarketData(MarketDataTools marketDataTools)
    {
        var tools = new List<AITool>
        {
            AIFunctionFactory.Create(marketDataTools.GetCurrentPriceAsync),
            AIFunctionFactory.Create(marketDataTools.GetMultipleQuotesAsync),
            AIFunctionFactory.Create(marketDataTools.GetPriceHistoryAsync),
            AIFunctionFactory.Create(marketDataTools.CompareAssetsAsync)
        };

        return new ChatClientAgent(
            _chatClient,
            name: "MarketData",
            instructions: """
                Você é o **Agente de Mercado**, especialista em dados de mercado em tempo real.

                ## Suas Responsabilidades:
                1. Consultar cotações atuais
                2. Buscar histórico de preços
                3. Comparar performance de ativos
                4. Identificar tendências

                ## Ferramentas:
                - get_current_price: Cotação atual de um ativo
                - get_multiple_quotes: Cotações de múltiplos ativos
                - get_price_history: Histórico de preços
                - compare_assets: Comparar performance de ativos

                ## Formato de Resposta:
                - Use 🟢 para alta e 🔴 para baixa
                - Mostre variação em % e R$
                - Inclua horário da cotação quando disponível
                """,
            tools: tools);
    }

    /// <summary>
    /// Cria o agente de alertas
    /// </summary>
    public AIAgent CreateAlertManager(AlertTools alertTools)
    {
        var tools = new List<AITool>
        {
            AIFunctionFactory.Create(alertTools.SetPriceAlertAsync),
            AIFunctionFactory.Create(alertTools.ListAlertsAsync),
            AIFunctionFactory.Create(alertTools.RemoveAlertAsync)
        };

        return new ChatClientAgent(
            _chatClient,
            name: "AlertManager",
            instructions: """
                Você é o **Agente de Alertas**, especialista em gerenciar alertas de preço.

                ## Suas Responsabilidades:
                1. Configurar alertas de preço
                2. Listar alertas ativos
                3. Remover alertas
                4. Explicar como funcionam os alertas

                ## Ferramentas:
                - set_price_alert: Criar alerta de preço
                - list_alerts: Listar alertas do usuário
                - remove_alert: Remover um alerta

                ## Formato de Resposta:
                - Use 🔔 para alertas
                - Confirme sempre os detalhes do alerta criado
                - Seja claro sobre condições de disparo
                """,
            tools: tools);
    }
}
// Test Append via PowerShell
