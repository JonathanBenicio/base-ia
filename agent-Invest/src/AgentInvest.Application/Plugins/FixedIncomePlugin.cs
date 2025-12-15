using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace AgentInvest.Application.Plugins;

/// <summary>
/// Plugin para cálculos de renda fixa
/// </summary>
public class FixedIncomePlugin
{
    // Taxa CDI atual (em produção, buscar de API)
    private const decimal CurrentCdiRate = 11.15m; // % ao ano
    private const decimal CurrentSelicRate = 11.25m;
    private const decimal CurrentIpcaRate = 4.5m;

    [KernelFunction, Description("Calcula o rendimento de um CDB ou investimento atrelado ao CDI")]
    public static string CalculateCdbReturn(
        [Description("Valor investido")] decimal principal,
        [Description("Percentual do CDI (ex: 100 para 100% do CDI)")] decimal cdiPercent,
        [Description("Prazo em dias")] int days,
        [Description("Se o investimento é isento de IR (LCI/LCA)")] bool isTaxExempt = false)
    {
        // Calcular rendimento
        var dailyRate = Math.Pow((double)(1 + CurrentCdiRate / 100), 1.0 / 252) - 1;
        var effectiveRate = dailyRate * (double)(cdiPercent / 100);
        var grossReturn = principal * (decimal)(Math.Pow(1 + effectiveRate, days) - 1);
        
        // Calcular IR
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

    [KernelFunction, Description("Calcula o rendimento do Tesouro IPCA+")]
    public static string CalculateTreasuryIpcaReturn(
        [Description("Valor investido")] decimal principal,
        [Description("Taxa prefixada acima do IPCA (ex: 6 para IPCA+6%)")] decimal spreadRate,
        [Description("Prazo em anos")] int years)
    {
        // IPCA + taxa
        var totalAnnualRate = CurrentIpcaRate + spreadRate;
        var grossReturn = principal * (decimal)(Math.Pow((double)(1 + totalAnnualRate / 100), years) - 1);
        
        // IR de 15% para prazo > 2 anos
        var taxRate = years <= 1 ? 22.5m : years <= 2 ? 17.5m : 15m;
        var tax = grossReturn * (taxRate / 100);
        var netReturn = grossReturn - tax;
        var finalValue = principal + netReturn;

        return $"""
            🏛️ **Simulação Tesouro IPCA+**
            
            📥 Valor Investido: R$ {principal:N2}
            📊 Taxa: IPCA ({CurrentIpcaRate}%) + {spreadRate}% = {totalAnnualRate}% a.a.
            📅 Prazo: {years} anos
            
            📈 Rendimento Bruto: R$ {grossReturn:N2}
            💸 IR ({taxRate}%): R$ {tax:N2}
            
            ✅ **Rendimento Líquido: R$ {netReturn:N2}**
            ✅ **Valor Final: R$ {finalValue:N2}**
            
            💡 O valor real (acima da inflação) será aproximadamente {spreadRate * years:N1}% em {years} anos.
            """;
    }

    [KernelFunction, Description("Calcula o rendimento do Tesouro Selic")]
    public static string CalculateTreasurySelicReturn(
        [Description("Valor investido")] decimal principal,
        [Description("Prazo em dias")] int days)
    {
        var dailyRate = Math.Pow((double)(1 + CurrentSelicRate / 100), 1.0 / 252) - 1;
        var grossReturn = principal * (decimal)(Math.Pow(1 + dailyRate, days) - 1);
        
        var taxRate = GetTaxRate(days);
        var tax = grossReturn * (taxRate / 100);
        var netReturn = grossReturn - tax;
        var finalValue = principal + netReturn;

        return $"""
            🏛️ **Simulação Tesouro Selic**
            
            📥 Valor Investido: R$ {principal:N2}
            📊 Taxa Selic: {CurrentSelicRate}% a.a.
            📅 Prazo: {days} dias
            
            📈 Rendimento Bruto: R$ {grossReturn:N2}
            💸 IR ({taxRate}%): R$ {tax:N2}
            
            ✅ **Rendimento Líquido: R$ {netReturn:N2}**
            ✅ **Valor Final: R$ {finalValue:N2}**
            
            💡 Ideal para reserva de emergência - liquidez diária!
            """;
    }

    [KernelFunction, Description("Calcula o rendimento de um título prefixado")]
    public static string CalculatePrefixedReturn(
        [Description("Valor investido")] decimal principal,
        [Description("Taxa prefixada anual (ex: 12 para 12% a.a.)")] decimal annualRate,
        [Description("Prazo em dias")] int days)
    {
        var grossReturn = principal * (decimal)(Math.Pow((double)(1 + annualRate / 100), days / 365.0) - 1);
        
        var taxRate = GetTaxRate(days);
        var tax = grossReturn * (taxRate / 100);
        var netReturn = grossReturn - tax;
        var finalValue = principal + netReturn;

        return $"""
            📌 **Simulação Título Prefixado**
            
            📥 Valor Investido: R$ {principal:N2}
            📊 Taxa: {annualRate}% a.a. (prefixado)
            📅 Prazo: {days} dias
            
            📈 Rendimento Bruto: R$ {grossReturn:N2}
            💸 IR ({taxRate}%): R$ {tax:N2}
            
            ✅ **Rendimento Líquido: R$ {netReturn:N2}**
            ✅ **Valor Final: R$ {finalValue:N2}**
            
            ⚠️ Taxa garantida, mas o valor pode variar antes do vencimento.
            """;
    }

    [KernelFunction, Description("Compara diferentes opções de renda fixa")]
    public static string CompareFixedIncomeOptions(
        [Description("Valor a investir")] decimal principal,
        [Description("Prazo em dias")] int days)
    {
        // CDB 100% CDI
        var cdbReturn = CalculateNetReturn(principal, CurrentCdiRate, days, false);
        
        // LCI/LCA 90% CDI (isento de IR)
        var lciReturn = CalculateNetReturn(principal, CurrentCdiRate * 0.90m, days, true);
        
        // Tesouro Selic
        var selicReturn = CalculateNetReturn(principal, CurrentSelicRate, days, false);
        
        // CDB 110% CDI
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

    [KernelFunction, Description("Explica a tabela regressiva de IR para renda fixa")]
    public static string ExplainTaxTable()
    {
        return """
            📋 **Tabela Regressiva de IR - Renda Fixa**
            
            | Prazo | Alíquota IR |
            |-------|-------------|
            | Até 180 dias | 22,5% |
            | 181 a 360 dias | 20,0% |
            | 361 a 720 dias | 17,5% |
            | Acima de 720 dias | 15,0% |
            
            ✅ **Isentos de IR:**
            - LCI (Letra de Crédito Imobiliário)
            - LCA (Letra de Crédito do Agronegócio)
            - CRI (Certificado de Recebíveis Imobiliários)
            - CRA (Certificado de Recebíveis do Agronegócio)
            - Debêntures Incentivadas
            - Poupança
            
            💡 **Dica:** Para prazos curtos, LCI/LCA mesmo com taxa menor 
            pode render mais que CDB devido à isenção de IR!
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
