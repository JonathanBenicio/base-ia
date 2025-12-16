using System.ComponentModel;
using AgentInvest.Domain.Entities;
using AgentInvest.Domain.Interfaces;

namespace AgentInvest.Application.Tools;

/// <summary>
/// Ferramentas de importação para inserir transações no banco
/// Usa [Description] para compatibilidade com AIFunctionFactory.Create
/// </summary>
public class ImportTools
{
    private readonly IPortfolioRepository _portfolioRepo;
    private readonly IAssetRepository _assetRepo;
    private readonly ITransactionRepository _transactionRepo;

    public ImportTools(
        IPortfolioRepository portfolioRepo,
        IAssetRepository assetRepo,
        ITransactionRepository transactionRepo)
    {
        _portfolioRepo = portfolioRepo;
        _assetRepo = assetRepo;
        _transactionRepo = transactionRepo;
    }

    [Description("Adiciona uma transação de compra ou venda ao portfólio")]
    public async Task<string> AddTransactionAsync(
        [Description("ID do usuário")] string userId,
        [Description("Código do ativo")] string ticker,
        [Description("Tipo: 'buy'/'compra' ou 'sell'/'venda'")] string type,
        [Description("Quantidade")] decimal quantity,
        [Description("Preço por unidade")] decimal price,
        [Description("Data da transação (formato: yyyy-MM-dd)")] string? date = null)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId);
        if (portfolio == null)
            return "❌ Portfólio não encontrado. Crie um portfólio primeiro.";

        var asset = portfolio.Assets.FirstOrDefault(a => 
            a.Ticker.Equals(ticker, StringComparison.OrdinalIgnoreCase));

        if (asset == null)
        {
            // Criar ativo se não existir
            asset = new Asset
            {
                Id = Guid.NewGuid(),
                PortfolioId = portfolio.Id,
                Ticker = ticker.ToUpper(),
                Name = ticker.ToUpper(),
                Type = AssetType.Stock,
                Quantity = 0,
                AveragePrice = 0
            };
            await _assetRepo.CreateAsync(asset);
        }

        var transactionDate = string.IsNullOrEmpty(date) 
            ? DateTime.Today 
            : DateTime.Parse(date);

        var transactionType = type.ToLower() switch
        {
            "buy" or "compra" or "c" => TransactionType.Buy,
            "sell" or "venda" or "v" => TransactionType.Sell,
            _ => TransactionType.Buy
        };

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            AssetId = asset.Id,
            Type = transactionType,
            Quantity = quantity,
            Price = price,
            TransactionDate = transactionDate
        };

        await _transactionRepo.CreateAsync(transaction);

        // Atualizar quantidade e preço médio do ativo
        if (transactionType == TransactionType.Buy)
        {
            var totalInvested = (asset.Quantity * asset.AveragePrice) + (quantity * price);
            asset.Quantity += quantity;
            asset.AveragePrice = asset.Quantity > 0 ? totalInvested / asset.Quantity : 0;
        }
        else
        {
            asset.Quantity -= quantity;
        }

        await _assetRepo.UpdateAsync(asset);

        var actionEmoji = transactionType == TransactionType.Buy ? "📈" : "📉";
        var actionText = transactionType == TransactionType.Buy ? "Compra" : "Venda";

        return $"""
            ✅ **Transação registrada!**
            
            {actionEmoji} **{actionText}**
            📊 Ativo: {ticker.ToUpper()}
            🔢 Quantidade: {quantity}
            💵 Preço: R$ {price:N2}
            💰 Total: R$ {quantity * price:N2}
            📅 Data: {transactionDate:dd/MM/yyyy}
            
            📊 Posição atual em {ticker.ToUpper()}:
            - Quantidade: {asset.Quantity}
            - Preço médio: R$ {asset.AveragePrice:N2}
            """;
    }

    [Description("Adiciona um novo ativo ao portfólio")]
    public async Task<string> AddAssetAsync(
        [Description("ID do usuário")] string userId,
        [Description("Código do ativo")] string ticker,
        [Description("Nome do ativo")] string name,
        [Description("Tipo: stock, fii, fixedincome, treasury, etf, bdr, crypto")] string assetType,
        [Description("Setor (opcional)")] string? sector = null)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId);
        if (portfolio == null)
            return "❌ Portfólio não encontrado.";

        var existingAsset = portfolio.Assets.FirstOrDefault(a => 
            a.Ticker.Equals(ticker, StringComparison.OrdinalIgnoreCase));

        if (existingAsset != null)
            return $"⚠️ Ativo {ticker} já existe no portfólio.";

        var type = assetType.ToLower() switch
        {
            "stock" or "ação" => AssetType.Stock,
            "fii" or "reit" => AssetType.Reit,
            "fixedincome" or "renda fixa" => AssetType.FixedIncome,
            "treasury" or "tesouro" => AssetType.Treasury,
            "etf" => AssetType.Etf,
            "bdr" => AssetType.Bdr,
            "crypto" => AssetType.Crypto,
            _ => AssetType.Other
        };

        var asset = new Asset
        {
            Id = Guid.NewGuid(),
            PortfolioId = portfolio.Id,
            Ticker = ticker.ToUpper(),
            Name = name,
            Type = type,
            Sector = sector,
            Quantity = 0,
            AveragePrice = 0
        };

        await _assetRepo.CreateAsync(asset);

        return $"✅ Ativo **{ticker.ToUpper()}** ({name}) adicionado ao portfólio!";
    }
}
