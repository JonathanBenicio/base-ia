namespace AgentInvest.Domain.Entities;

/// <summary>
/// Representa uma transação de compra ou venda
/// </summary>
public class Transaction
{
    public Guid Id { get; set; }
    public Guid AssetId { get; set; }
    
    public TransactionType Type { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal TotalValue => Quantity * Price;
    public decimal? Fees { get; set; }
    
    public DateTime TransactionDate { get; set; }
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navegação
    public Asset Asset { get; set; } = null!;
}

public enum TransactionType
{
    Buy,        // Compra
    Sell,       // Venda
    Dividend,   // Dividendo
    JCP,        // Juros sobre Capital Próprio
    Bonus,      // Bonificação
    Split,      // Desdobramento
    Grouping    // Agrupamento
}
