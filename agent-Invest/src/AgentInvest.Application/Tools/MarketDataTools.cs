using System.ComponentModel;
using AgentInvest.Domain.Interfaces;
using Microsoft.Agents.AI;

namespace AgentInvest.Application.Tools;

/// <summary>
/// Ferramentas de dados de mercado para o Agent Framework
/// </summary>
public class MarketDataTools
{
    private readonly IMarketDataService _marketDataService;

    public MarketDataTools(IMarketDataService marketDataService)
    {
        _marketDataService = marketDataService;
    }

    [AgentTool("get_current_price")]
    [Description("Consulta o preço atual de um ativo na bolsa")]
    public async Task<string> GetCurrentPrice(string ticker)
    {
        var quote = await _marketDataService.GetQuoteAsync(ticker.ToUpper());
        
        if (quote == null)
            return $"Não foi possível encontrar cotação para {ticker}";

        var changeIcon = quote.Change >= 0 ? "🟢" : "🔴";
        var changeArrow = quote.Change >= 0 ? "▲" : "▼";

        return $"""
            📊 **{quote.Ticker}** - {quote.Name}
            
            💵 Preço: R$ {quote.Price:N2}
            {changeIcon} Variação: {changeArrow} R$ {Math.Abs(quote.Change):N2} ({quote.ChangePercent:N2}%)
            
            📈 Máxima: R$ {quote.High:N2}
            📉 Mínima: R$ {quote.Low:N2}
            🔄 Abertura: R$ {quote.Open:N2}
            📊 Volume: {quote.Volume:N0}
            
            🕐 Atualizado em: {quote.UpdatedAt:HH:mm:ss}
            """;
    }

    [AgentTool("get_multiple_quotes")]
    [Description("Consulta preços de múltiplos ativos")]
    public async Task<string> GetMultipleQuotes(string tickers)
    {
        var tickerList = tickers.Split(',').Select(t => t.Trim().ToUpper()).ToList();
        var quotes = await _marketDataService.GetQuotesAsync(tickerList);

        if (!quotes.Any())
            return "Não foi possível obter cotações.";

        var result = "📊 **Cotações Atuais**\n\n";

        foreach (var quote in quotes.OrderBy(q => q.Ticker))
        {
            var icon = quote.Change >= 0 ? "🟢" : "🔴";
            var arrow = quote.Change >= 0 ? "▲" : "▼";
            result += $"{icon} **{quote.Ticker}**: R$ {quote.Price:N2} ({arrow} {quote.ChangePercent:N2}%)\n";
        }

        return result;
    }

    [AgentTool("get_price_history")]
    [Description("Consulta histórico de preços de um ativo")]
    public async Task<string> GetPriceHistory(string ticker, int days = 30)
    {
        var to = DateTime.Now;
        var from = to.AddDays(-days);
        
        var history = await _marketDataService.GetHistoricalPricesAsync(ticker.ToUpper(), from, to);
        var prices = history.ToList();

        if (!prices.Any())
            return $"Não foi possível obter histórico de {ticker}";

        var first = prices.First();
        var last = prices.Last();
        var variation = ((last.Close - first.Close) / first.Close) * 100;
        var maxPrice = prices.Max(p => p.High);
        var minPrice = prices.Min(p => p.Low);
        var avgVolume = prices.Average(p => p.Volume);

        return $"""
            📈 **Histórico de {ticker.ToUpper()}** (últimos {days} dias)
            
            📅 Período: {from:dd/MM/yyyy} a {to:dd/MM/yyyy}
            
            💵 Primeiro Fechamento: R$ {first.Close:N2}
            💵 Último Fechamento: R$ {last.Close:N2}
            {(variation >= 0 ? "📈" : "📉")} Variação: {variation:N2}%
            
            📊 Máxima do Período: R$ {maxPrice:N2}
            📉 Mínima do Período: R$ {minPrice:N2}
            📊 Volume Médio: {avgVolume:N0}
            """;
    }

    [AgentTool("compare_assets")]
    [Description("Compara performance de dois ativos")]
    public async Task<string> CompareAssets(string ticker1, string ticker2, int days = 30)
    {
        var to = DateTime.Now;
        var from = to.AddDays(-days);

        var history1 = (await _marketDataService.GetHistoricalPricesAsync(ticker1.ToUpper(), from, to)).ToList();
        var history2 = (await _marketDataService.GetHistoricalPricesAsync(ticker2.ToUpper(), from, to)).ToList();

        if (!history1.Any() || !history2.Any())
            return "Não foi possível obter histórico para comparação.";

        var var1 = ((history1.Last().Close - history1.First().Close) / history1.First().Close) * 100;
        var var2 = ((history2.Last().Close - history2.First().Close) / history2.First().Close) * 100;

        var winner = var1 > var2 ? ticker1.ToUpper() : ticker2.ToUpper();

        return $"""
            📊 **Comparação: {ticker1.ToUpper()} vs {ticker2.ToUpper()}**
            (últimos {days} dias)
            
            {ticker1.ToUpper()}: {(var1 >= 0 ? "📈" : "📉")} {var1:N2}%
            {ticker2.ToUpper()}: {(var2 >= 0 ? "📈" : "📉")} {var2:N2}%
            
            🏆 Vencedor: **{winner}** (+{Math.Abs(var1 - var2):N2} pontos percentuais)
            """;
    }
}
