using System.ComponentModel;

namespace AgentInvest.Application.Tools;

/// <summary>
/// Ferramentas de cálculos financeiros para o Agent Framework
/// Usa [Description] para compatibilidade com AIFunctionFactory.Create
/// </summary>
public class CalculatorTools
{
    // Taxa CDI atual (em produção, buscar de API)
    private const decimal CurrentCdiRate = 11.15m;
    private const decimal CurrentSelicRate = 11.25m;

    [Description("Calcula o retorno percentual entre dois valores")]
    public static double CalculateReturn(
        [Description("Preço de compra")] decimal buyPrice, 
        [Description("Preço atual")] decimal currentPrice)
    {
        if (buyPrice == 0) return 0;
        return (double)(((currentPrice - buyPrice) / buyPrice) * 100);
    }

    [Description("Calcula o rendimento de dividendos (Dividend Yield)")]
    public static double CalculateDividendYield(
        [Description("Dividendo anual")] decimal annualDividend, 
        [Description("Preço atual")] decimal currentPrice)
    {
        if (currentPrice == 0) return 0;
        return (double)((annualDividend / currentPrice) * 100);
    }

    [Description("Calcula o preço médio após nova compra")]
    public static decimal CalculateAveragePrice(
        [Description("Quantidade atual")] decimal currentQuantity,
        [Description("Preço médio atual")] decimal currentAveragePrice,
        [Description("Nova quantidade")] decimal newQuantity,
        [Description("Novo preço")] decimal newPrice)
    {
        var totalQuantity = currentQuantity + newQuantity;
        if (totalQuantity == 0) return 0;
        
        var totalInvested = (currentQuantity * currentAveragePrice) + (newQuantity * newPrice);
        return totalInvested / totalQuantity;
    }

    [Description("Calcula o lucro ou prejuízo de uma posição")]
    public static string CalculateProfitLoss(
        [Description("Quantidade")] decimal quantity, 
        [Description("Preço médio")] decimal averagePrice, 
        [Description("Preço atual")] decimal currentPrice)
    {
        var invested = quantity * averagePrice;
        var currentValue = quantity * currentPrice;
        var profitLoss = currentValue - invested;
        var profitLossPercent = invested > 0 ? (profitLoss / invested) * 100 : 0;

        var status = profitLoss >= 0 ? "✅ Lucro" : "❌ Prejuízo";
        
        return $"""
            {status}
            💰 Total Investido: R$ {invested:N2}
            📊 Valor Atual: R$ {currentValue:N2}
            {(profitLoss >= 0 ? "📈" : "📉")} Resultado: R$ {profitLoss:N2} ({profitLossPercent:N2}%)
            """;
    }

    [Description("Simula rendimento de CDB ou investimento atrelado ao CDI")]
    public static string CalculateCdbReturn(
        [Description("Valor investido")] decimal principal,
        [Description("Percentual do CDI (ex: 100 para 100%)")] decimal cdiPercent,
        [Description("Prazo em dias")] int days,
        [Description("Isento de IR (true para LCI/LCA)")] bool isTaxExempt = false)
    {
        var dailyRate = Math.Pow((double)(1 + CurrentCdiRate / 100), 1.0 / 252) - 1;
        var effectiveRate = dailyRate * (double)(cdiPercent / 100);
        var grossReturn = principal * (decimal)(Math.Pow(1 + effectiveRate, days) - 1);
        
        var taxRate = isTaxExempt ? 0 : GetTaxRate(days);
        var tax = grossReturn * (taxRate / 100);
        var netReturn = grossReturn - tax;
        var finalValue = principal + netReturn;

        var returnPercent = (netReturn / principal) * 100;
        var annualizedReturn = (decimal)(Math.Pow((double)(1 + returnPercent / 100), 365.0 / days) - 1) * 100;

        return $"""
            💰 **Simulação de CDB/CDI**
            
            📥 Valor Investido: R$ {principal:N2}
            📊 Taxa: {cdiPercent}% do CDI ({CurrentCdiRate}% a.a.)
            📅 Prazo: {days} dias ({days / 30:N0} meses)
            
            📈 Rendimento Bruto: R$ {grossReturn:N2}
            {(isTaxExempt ? "✅ Isento de IR" : $"💸 IR ({taxRate}%): R$ {tax:N2}")}
            
            ✅ **Rendimento Líquido: R$ {netReturn:N2}**
            ✅ **Valor Final: R$ {finalValue:N2}**
            📊 Retorno: {returnPercent:N2}% ({annualizedReturn:N2}% a.a.)
            """;
    }

    [Description("Compara diferentes opções de renda fixa")]
    public static string CompareFixedIncomeOptions(
        [Description("Valor investido")] decimal principal, 
        [Description("Prazo em dias")] int days)
    {
        var cdbReturn = CalculateNetReturn(principal, CurrentCdiRate, days, false);
        var lciReturn = CalculateNetReturn(principal, CurrentCdiRate * 0.90m, days, true);
        var selicReturn = CalculateNetReturn(principal, CurrentSelicRate, days, false);
        var cdb110Return = CalculateNetReturn(principal, CurrentCdiRate * 1.10m, days, false);

        var options = new[]
        {
            ("CDB 100% CDI", cdbReturn),
            ("LCI/LCA 90% CDI", lciReturn),
            ("Tesouro Selic", selicReturn),
            ("CDB 110% CDI", cdb110Return)
        }.OrderByDescending(x => x.Item2).ToList();

        var result = $"""
            📊 **Comparativo de Renda Fixa**
            
            💵 Valor: R$ {principal:N2}
            📅 Prazo: {days} dias
            🏦 CDI: {CurrentCdiRate}% a.a. | Selic: {CurrentSelicRate}% a.a.
            
            **Rendimento Líquido:**
            """;

        var rank = 1;
        foreach (var (name, netReturn) in options)
        {
            var icon = rank == 1 ? "🥇" : rank == 2 ? "🥈" : rank == 3 ? "🥉" : "  ";
            result += $"\n{icon} {name}: R$ {netReturn:N2}";
            rank++;
        }

        result += $"\n\n💡 Melhor opção: **{options[0].Item1}**";

        return result;
    }

    [Description("Compara rentabilidade obtida com CDI")]
    public static string CompareWithCdi(
        [Description("Rentabilidade obtida em %")] decimal returnPercent, 
        [Description("CDI do período em %")] decimal cdiPercent)
    {
        var beatsCdi = returnPercent > cdiPercent;
        var difference = returnPercent - cdiPercent;
        var percentOfCdi = cdiPercent > 0 ? (returnPercent / cdiPercent) * 100 : 0;

        return $"""
            📊 **Comparação com CDI**
            
            📈 Sua Rentabilidade: {returnPercent:N2}%
            🏦 CDI no Período: {cdiPercent:N2}%
            
            {(beatsCdi ? "✅" : "❌")} Você {(beatsCdi ? "superou" : "ficou abaixo do")} CDI em {Math.Abs(difference):N2} pontos percentuais
            📊 Rentabilidade equivale a {percentOfCdi:N1}% do CDI
            """;
    }

    private static decimal GetTaxRate(int days) => days switch
    {
        <= 180 => 22.5m,
        <= 360 => 20.0m,
        <= 720 => 17.5m,
        _ => 15.0m
    };

    private static decimal CalculateNetReturn(decimal principal, decimal annualRate, int days, bool isTaxExempt)
    {
        var dailyRate = Math.Pow((double)(1 + annualRate / 100), 1.0 / 252) - 1;
        var grossReturn = principal * (decimal)(Math.Pow(1 + dailyRate, days) - 1);
        
        if (isTaxExempt) return grossReturn;
        
        var taxRate = GetTaxRate(days);
        return grossReturn * (1 - taxRate / 100);
    }
}
