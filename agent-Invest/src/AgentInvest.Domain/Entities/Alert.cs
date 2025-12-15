namespace AgentInvest.Domain.Entities;

/// <summary>
/// Representa um alerta de preço configurado pelo usuário
/// </summary>
public class Alert
{
    public Guid Id { get; set; }
    public Guid PortfolioId { get; set; }
    
    public string Ticker { get; set; } = string.Empty;
    public AlertType Type { get; set; }
    public AlertCondition Condition { get; set; }
    public decimal TargetValue { get; set; }
    
    public bool IsActive { get; set; } = true;
    public bool IsTriggered { get; set; } = false;
    public DateTime? TriggeredAt { get; set; }
    
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
    
    // Navegação
    public Portfolio Portfolio { get; set; } = null!;
    
    /// <summary>
    /// Verifica se o alerta deve ser disparado com base no preço atual
    /// </summary>
    public bool ShouldTrigger(decimal currentPrice)
    {
        if (!IsActive || IsTriggered) return false;
        if (ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value) return false;
        
        return Condition switch
        {
            AlertCondition.Above => currentPrice >= TargetValue,
            AlertCondition.Below => currentPrice <= TargetValue,
            AlertCondition.Equals => Math.Abs(currentPrice - TargetValue) < 0.01m,
            _ => false
        };
    }
}

public enum AlertType
{
    Price,          // Alerta de preço
    PercentChange,  // Variação percentual
    Volume,         // Volume negociado
    Dividend        // Pagamento de dividendo
}

public enum AlertCondition
{
    Above,  // Maior ou igual
    Below,  // Menor ou igual
    Equals  // Igual (com tolerância)
}
