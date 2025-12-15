using System.ComponentModel;
using AgentInvest.Domain.Entities;
using AgentInvest.Domain.Interfaces;
using Microsoft.Agents.AI;

namespace AgentInvest.Application.Tools;

/// <summary>
/// Ferramentas de alertas para o Agent Framework
/// </summary>
public class AlertTools
{
    private readonly IAlertRepository _alertRepo;
    private readonly IPortfolioRepository _portfolioRepo;
    private readonly IMarketDataService _marketDataService;

    public AlertTools(
        IAlertRepository alertRepo,
        IPortfolioRepository portfolioRepo,
        IMarketDataService marketDataService)
    {
        _alertRepo = alertRepo;
        _portfolioRepo = portfolioRepo;
        _marketDataService = marketDataService;
    }

    [AgentTool("set_price_alert")]
    [Description("Configura um alerta de preço para um ativo")]
    public async Task<string> SetPriceAlert(
        string userId,
        string ticker,
        decimal targetPrice,
        string condition,
        string? message = null)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId);
        if (portfolio == null)
            return "Portfólio não encontrado.";

        var alertCondition = condition.ToLower() switch
        {
            "above" or "acima" => AlertCondition.Above,
            "below" or "abaixo" => AlertCondition.Below,
            _ => AlertCondition.Below
        };

        var quote = await _marketDataService.GetQuoteAsync(ticker.ToUpper());
        var currentPrice = quote?.Price ?? 0;

        var alert = new Alert
        {
            Id = Guid.NewGuid(),
            PortfolioId = portfolio.Id,
            Ticker = ticker.ToUpper(),
            Type = AlertType.Price,
            Condition = alertCondition,
            TargetValue = targetPrice,
            Message = message
        };

        await _alertRepo.CreateAsync(alert);

        var conditionText = alertCondition == AlertCondition.Above ? "subir acima de" : "cair abaixo de";

        return $"""
            ✅ **Alerta Configurado!**
            
            📊 Ativo: {ticker.ToUpper()}
            🎯 Alerta quando: {conditionText} R$ {targetPrice:N2}
            💵 Preço atual: R$ {currentPrice:N2}
            
            Você será notificado quando o preço atingir o valor definido.
            """;
    }

    [AgentTool("list_alerts")]
    [Description("Lista todos os alertas ativos do usuário")]
    public async Task<string> ListAlerts(string userId)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId);
        if (portfolio == null)
            return "Portfólio não encontrado.";

        var alerts = await _alertRepo.GetByPortfolioIdAsync(portfolio.Id);
        var activeAlerts = alerts.Where(a => a.IsActive && !a.IsTriggered).ToList();

        if (!activeAlerts.Any())
            return "📭 Você não tem alertas ativos no momento.";

        var result = $"🔔 **Seus Alertas Ativos ({activeAlerts.Count})**\n\n";

        foreach (var alert in activeAlerts.OrderBy(a => a.Ticker))
        {
            var condition = alert.Condition == AlertCondition.Above ? ">" : "<";
            result += $"• **{alert.Ticker}** {condition} R$ {alert.TargetValue:N2}\n";
            if (!string.IsNullOrEmpty(alert.Message))
                result += $"  📝 {alert.Message}\n";
        }

        return result;
    }

    [AgentTool("remove_alert")]
    [Description("Remove um alerta existente")]
    public async Task<string> RemoveAlert(string userId, string ticker)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId);
        if (portfolio == null)
            return "Portfólio não encontrado.";

        var alerts = await _alertRepo.GetByPortfolioIdAsync(portfolio.Id);
        var alert = alerts.FirstOrDefault(a => 
            a.Ticker.Equals(ticker, StringComparison.OrdinalIgnoreCase) && 
            a.IsActive);

        if (alert == null)
            return $"Não foi encontrado alerta ativo para {ticker}.";

        await _alertRepo.DeleteAsync(alert.Id);

        return $"✅ Alerta para {ticker.ToUpper()} removido com sucesso.";
    }
}
