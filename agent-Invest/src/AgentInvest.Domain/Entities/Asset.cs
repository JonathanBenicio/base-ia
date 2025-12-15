namespace AgentInvest.Domain.Entities;

/// <summary>
/// Representa um ativo no portfólio (ação, FII, renda fixa, etc)
/// </summary>
public class Asset
{
    public Guid Id { get; set; }
    public Guid PortfolioId { get; set; }
    
    public string Ticker { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AssetType Type { get; set; }
    public string Sector { get; set; } = string.Empty;
    
    public decimal Quantity { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal TotalInvested => Quantity * AveragePrice;
    
    public decimal? CurrentPrice { get; set; }
    public decimal? CurrentValue => CurrentPrice.HasValue ? Quantity * CurrentPrice.Value : null;
    public decimal? ProfitLoss => CurrentValue.HasValue ? CurrentValue.Value - TotalInvested : null;
    public decimal? ProfitLossPercent => TotalInvested > 0 && ProfitLoss.HasValue 
        ? (ProfitLoss.Value / TotalInvested) * 100 
        : null;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegação
    public Portfolio Portfolio { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

public enum AssetType
{
    Stock,          // Ação
    Reit,           // FII (Fundo Imobiliário)
    FixedIncome,    // Renda Fixa
    Treasury,       // Tesouro Direto
    Crypto,         // Criptomoeda
    Fund,           // Fundo de Investimento
    Etf,            // ETF
    Bdr,            // BDR
    Other           // Outros
}
