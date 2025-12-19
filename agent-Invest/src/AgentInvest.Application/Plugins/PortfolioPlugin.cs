using System.ComponentModel;
using AgentInvest.Domain.Entities;
using AgentInvest.Domain.Interfaces;
using Microsoft.SemanticKernel;

namespace AgentInvest.Application.Plugins;

/// <summary>
/// Plugin para consultar e analisar o portfólio
/// </summary>
public class PortfolioPlugin
{
    private readonly IPortfolioRepository _portfolioRepo;
    private readonly IAssetRepository _assetRepo;
    private readonly IMarketDataService _marketDataService;

    public PortfolioPlugin(
        IPortfolioRepository portfolioRepo,
        IAssetRepository assetRepo,
        IMarketDataService marketDataService)
    {
        _portfolioRepo = portfolioRepo;
        _assetRepo = assetRepo;
        _marketDataService = marketDataService;
    }

    [KernelFunction, Description("Obtém a composição completa do portfólio com valores atualizados")]
    public async Task<string> GetPortfolioSummary(
        [Description("ID do usuário")] string userId)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId);
        if (portfolio == null) return "Portfólio não encontrado.";

        // Atualizar preços
        var tickers = portfolio.Assets.Select(a => a.Ticker).ToList();
        if (tickers.Any())
        {
            var quotes = await _marketDataService.GetQuotesAsync(tickers);
            var quoteDict = quotes.ToDictionary(q => q.Ticker, q => q.Price);

            foreach (var asset in portfolio.Assets)
            {
                if (quoteDict.TryGetValue(asset.Ticker, out var price))
                    asset.CurrentPrice = price;
            }
        }

        var summary = $"""
            📊 **Portfólio: {portfolio.Name}**
            
            💰 Total Investido: R$ {portfolio.TotalInvested:N2}
            📈 Valor Atual: R$ {portfolio.TotalCurrentValue:N2}
            {(portfolio.TotalProfitLoss >= 0 ? "✅" : "❌")} Lucro/Prejuízo: R$ {portfolio.TotalProfitLoss:N2} ({portfolio.TotalProfitLossPercent:N2}%)
            
            **Ativos ({portfolio.Assets.Count}):**
            """;

        foreach (var asset in portfolio.Assets.OrderByDescending(a => a.TotalInvested))
        {
            var icon = asset.ProfitLoss >= 0 ? "🟢" : "🔴";
            summary += $"\n{icon} {asset.Ticker}: R$ {asset.CurrentValue:N2} ({asset.ProfitLossPercent:N2}%)";
        }

        return summary;
    }

    [KernelFunction, Description("Analisa a diversificação do portfólio")]
    public async Task<string> AnalyzeDiversification(
        [Description("ID do usuário")] string userId)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId);
        if (portfolio == null) return "Portfólio não encontrado.";

        var byType = portfolio.GetAllocationByType();
        var bySector = portfolio.GetAllocationBySector();

        var analysis = "📊 **Análise de Diversificação**\n\n**Por Tipo de Ativo:**\n";
        
        foreach (var (type, percent) in byType.OrderByDescending(x => x.Value))
        {
            analysis += $"- {type}: {percent:N1}%\n";
        }

        analysis += "\n**Por Setor:**\n";
        foreach (var (sector, percent) in bySector.OrderByDescending(x => x.Value))
        {
            analysis += $"- {sector}: {percent:N1}%\n";
        }

        // Insights
        analysis += "\n**💡 Insights:**\n";
        
        if (byType.TryGetValue(AssetType.Stock, out var stockPercent) && stockPercent > 70)
            analysis += "⚠️ Alta concentração em ações. Considere diversificar com renda fixa.\n";
        
        if (bySector.Values.Any(v => v > 30))
            analysis += "⚠️ Um setor representa mais de 30% do portfólio. Risco de concentração.\n";
        
        if (byType.Count >= 4 && bySector.Count >= 5)
            analysis += "✅ Boa diversificação por tipo de ativo e setor.\n";

        return analysis;
    }

    [KernelFunction, Description("Lista os ativos do portfólio")]
    public async Task<string> ListAssets(
        [Description("ID do usuário")] string userId,
        [Description("Filtrar por tipo: Stock, Reit, FixedIncome, etc (opcional)")] string? assetType = null)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId);
        if (portfolio == null) return "Portfólio não encontrado.";

        var assets = portfolio.Assets.AsEnumerable();
        
        if (!string.IsNullOrEmpty(assetType) && Enum.TryParse<AssetType>(assetType, true, out var type))
        {
            assets = assets.Where(a => a.Type == type);
        }

        var result = "📋 **Lista de Ativos**\n\n";
        
        foreach (var asset in assets.OrderBy(a => a.Type).ThenBy(a => a.Ticker))
        {
            result += $"**{asset.Ticker}** ({asset.Type})\n";
            result += $"  Quantidade: {asset.Quantity}\n";
            result += $"  Preço Médio: R$ {asset.AveragePrice:N2}\n";
            result += $"  Total Investido: R$ {asset.TotalInvested:N2}\n\n";
        }

        return result;
    }

    [KernelFunction, Description("Adiciona um ativo ou transação ao portfólio")]
    public async Task<string> AddAsset(
        [Description("ID do usuário")] string userId,
        [Description("Código do ativo (ex: PETR4)")] string ticker,
        [Description("Quantidade")] decimal quantity,
        [Description("Preço unitário")] decimal price,
        [Description("Tipo: Stock, Reit, FixedIncome, etc")] string assetType)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId);
        if (portfolio == null) return "Portfólio não encontrado para este usuário.";

        ticker = ticker.ToUpper().Trim();
        if (!Enum.TryParse<AssetType>(assetType, true, out var type))
            type = AssetType.Stock;

        var asset = portfolio.Assets.FirstOrDefault(a => a.Ticker == ticker);
        if (asset == null)
        {
            asset = new Asset
            {
                PortfolioId = portfolio.Id,
                Ticker = ticker,
                Name = ticker, // Nome temporário
                Type = type,
                Quantity = quantity,
                AveragePrice = price
            };
            portfolio.Assets.Add(asset);
        }
        else
        {
            // Atualizar preço médio e quantidade
            var totalOldValue = asset.Quantity * asset.AveragePrice;
            var totalNewValue = quantity * price;
            asset.Quantity += quantity;
            asset.AveragePrice = (totalOldValue + totalNewValue) / asset.Quantity;
        }

        await _portfolioRepo.UpdateAsync(portfolio);
        return $"✅ Sucesso: Adicionado {quantity} de {ticker} ao portfólio.";
    }
}
