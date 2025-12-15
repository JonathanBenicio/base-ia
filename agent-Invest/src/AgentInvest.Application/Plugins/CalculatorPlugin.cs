using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace AgentInvest.Application.Plugins;

/// <summary>
/// Plugin para cálculos financeiros
/// </summary>
public class CalculatorPlugin
{
    [KernelFunction, Description("Calcula o retorno percentual entre dois valores")]
    public static double CalculateReturn(
        [Description("Preço de compra")] decimal buyPrice,
        [Description("Preço atual")] decimal currentPrice)
    {
        if (buyPrice == 0) return 0;
        return (double)(((currentPrice - buyPrice) / buyPrice) * 100);
    }

    [KernelFunction, Description("Calcula o rendimento de dividendos (Dividend Yield)")]
    public static double CalculateDividendYield(
        [Description("Dividendo anual por ação")] decimal annualDividend,
        [Description("Preço atual da ação")] decimal currentPrice)
    {
        if (currentPrice == 0) return 0;
        return (double)((annualDividend / currentPrice) * 100);
    }

    [KernelFunction, Description("Calcula o preço médio após nova compra")]
    public static decimal CalculateAveragePrice(
        [Description("Quantidade atual")] decimal currentQuantity,
        [Description("Preço médio atual")] decimal currentAveragePrice,
        [Description("Nova quantidade comprada")] decimal newQuantity,
        [Description("Preço da nova compra")] decimal newPrice)
    {
        var totalQuantity = currentQuantity + newQuantity;
        if (totalQuantity == 0) return 0;
        
        var totalInvested = (currentQuantity * currentAveragePrice) + (newQuantity * newPrice);
        return totalInvested / totalQuantity;
    }

    [KernelFunction, Description("Calcula o lucro ou prejuízo de uma posição")]
    public static string CalculateProfitLoss(
        [Description("Quantidade de ações")] decimal quantity,
        [Description("Preço médio de compra")] decimal averagePrice,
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

    [KernelFunction, Description("Calcula quanto precisa investir para atingir uma meta")]
    public static string CalculateInvestmentGoal(
        [Description("Valor atual investido")] decimal currentValue,
        [Description("Meta de valor")] decimal goalValue,
        [Description("Aporte mensal")] decimal monthlyContribution,
        [Description("Rentabilidade mensal esperada (%)"), ] decimal monthlyReturn = 0.8m)
    {
        if (monthlyContribution <= 0)
            return "Aporte mensal deve ser maior que zero.";

        var months = 0;
        var value = currentValue;
        var monthlyRate = monthlyReturn / 100;

        while (value < goalValue && months < 600) // máximo 50 anos
        {
            value = value * (1 + monthlyRate) + monthlyContribution;
            months++;
        }

        var years = months / 12;
        var remainingMonths = months % 12;

        return $"""
            🎯 **Meta: R$ {goalValue:N2}**
            
            📊 Valor Atual: R$ {currentValue:N2}
            💵 Aporte Mensal: R$ {monthlyContribution:N2}
            📈 Rentabilidade: {monthlyReturn:N2}% ao mês
            
            ⏱️ Tempo Estimado: {years} anos e {remainingMonths} meses
            💰 Total Aportado: R$ {months * monthlyContribution:N2}
            📈 Rendimentos: R$ {value - currentValue - (months * monthlyContribution):N2}
            """;
    }

    [KernelFunction, Description("Converte taxa de juros mensal para anual ou vice-versa")]
    public static string ConvertInterestRate(
        [Description("Taxa de juros")] decimal rate,
        [Description("Direção: 'monthly_to_annual' ou 'annual_to_monthly'")] string direction)
    {
        if (direction.ToLower().Contains("monthly_to_annual") || direction.ToLower().Contains("mensal"))
        {
            var annualRate = (Math.Pow((double)(1 + rate / 100), 12) - 1) * 100;
            return $"Taxa mensal de {rate:N2}% = {annualRate:N2}% ao ano";
        }
        else
        {
            var monthlyRate = (Math.Pow((double)(1 + rate / 100), 1.0 / 12) - 1) * 100;
            return $"Taxa anual de {rate:N2}% = {monthlyRate:N4}% ao mês";
        }
    }

    [KernelFunction, Description("Compara rentabilidade com CDI/SELIC")]
    public static string CompareWithCdi(
        [Description("Rentabilidade obtida (%)")] decimal returnPercent,
        [Description("CDI/SELIC no período (%)")] decimal cdiPercent)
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
}
