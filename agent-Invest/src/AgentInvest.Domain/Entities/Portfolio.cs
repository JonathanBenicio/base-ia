namespace AgentInvest.Domain.Entities;

/// <summary>
/// Representa um portfólio de investimentos de um usuário
/// </summary>
public class Portfolio
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = "Meu Portfólio";
    public string? Description { get; set; }
    
    public decimal TotalInvested => Assets.Sum(a => a.TotalInvested);
    public decimal? TotalCurrentValue => Assets.All(a => a.CurrentValue.HasValue) 
        ? Assets.Sum(a => a.CurrentValue!.Value) 
        : null;
    public decimal? TotalProfitLoss => TotalCurrentValue.HasValue 
        ? TotalCurrentValue.Value - TotalInvested 
        : null;
    public decimal? TotalProfitLossPercent => TotalInvested > 0 && TotalProfitLoss.HasValue 
        ? (TotalProfitLoss.Value / TotalInvested) * 100 
        : null;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegação
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    
    /// <summary>
    /// Calcula a distribuição por tipo de ativo
    /// </summary>
    public Dictionary<AssetType, decimal> GetAllocationByType()
    {
        if (TotalInvested == 0) return new();
        
        return Assets
            .GroupBy(a => a.Type)
            .ToDictionary(
                g => g.Key,
                g => (g.Sum(a => a.TotalInvested) / TotalInvested) * 100);
    }
    
    /// <summary>
    /// Calcula a distribuição por setor
    /// </summary>
    public Dictionary<string, decimal> GetAllocationBySector()
    {
        if (TotalInvested == 0) return new();
        
        return Assets
            .GroupBy(a => a.Sector)
            .ToDictionary(
                g => g.Key,
                g => (g.Sum(a => a.TotalInvested) / TotalInvested) * 100);
    }
}
