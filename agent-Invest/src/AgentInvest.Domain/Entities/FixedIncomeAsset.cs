namespace AgentInvest.Domain.Entities;

/// <summary>
/// Representa um investimento em renda fixa (CDB, LCI, LCA, Tesouro, etc)
/// </summary>
public class FixedIncomeAsset : Asset
{
    public FixedIncomeType FixedIncomeType { get; set; }
    
    /// <summary>
    /// Taxa contratada (ex: 100% do CDI, IPCA+6%, 12% a.a.)
    /// </summary>
    public decimal ContractedRate { get; set; }
    
    /// <summary>
    /// Indexador: CDI, IPCA, SELIC, PRE (prefixado)
    /// </summary>
    public RateIndexer Indexer { get; set; }
    
    /// <summary>
    /// Data de vencimento
    /// </summary>
    public DateTime MaturityDate { get; set; }
    
    /// <summary>
    /// Data de aplicação
    /// </summary>
    public DateTime ApplicationDate { get; set; }
    
    /// <summary>
    /// Emissor (banco, governo)
    /// </summary>
    public string Issuer { get; set; } = string.Empty;
    
    /// <summary>
    /// Tem garantia do FGC?
    /// </summary>
    public bool HasFgcGuarantee { get; set; }
    
    /// <summary>
    /// É isento de IR? (LCI, LCA, CRI, CRA)
    /// </summary>
    public bool IsTaxExempt { get; set; }
    
    /// <summary>
    /// Permite resgate antecipado?
    /// </summary>
    public bool AllowsEarlyRedemption { get; set; }
    
    /// <summary>
    /// Dias até o vencimento
    /// </summary>
    public int DaysToMaturity => (MaturityDate - DateTime.Now).Days;
    
    /// <summary>
    /// Calcula alíquota de IR baseada no prazo
    /// </summary>
    public decimal GetTaxRate()
    {
        if (IsTaxExempt) return 0;
        
        var days = (DateTime.Now - ApplicationDate).Days;
        return days switch
        {
            <= 180 => 22.5m,
            <= 360 => 20.0m,
            <= 720 => 17.5m,
            _ => 15.0m
        };
    }
}

public enum FixedIncomeType
{
    CDB,            // Certificado de Depósito Bancário
    LCI,            // Letra de Crédito Imobiliário
    LCA,            // Letra de Crédito do Agronegócio
    LC,             // Letra de Câmbio
    CRI,            // Certificado de Recebíveis Imobiliários
    CRA,            // Certificado de Recebíveis do Agronegócio
    Debenture,      // Debênture
    TesouroPrefixado,       // Tesouro Prefixado (LTN)
    TesouroSelic,           // Tesouro Selic (LFT)
    TesouroIPCA,            // Tesouro IPCA+ (NTN-B Principal)
    TesouroIPCAJuros,       // Tesouro IPCA+ com Juros (NTN-B)
    TesouroRendaMais,       // Tesouro RendA+
    TesouroEduca,           // Tesouro Educa+
    Poupanca,               // Caderneta de Poupança
    FundoRF,                // Fundo de Renda Fixa
    Other
}

public enum RateIndexer
{
    CDI,        // % do CDI
    IPCA,       // IPCA + taxa
    SELIC,      // % da Selic
    PRE,        // Prefixado
    IGPM,       // IGP-M + taxa
    TR          // TR + taxa (poupança)
}
