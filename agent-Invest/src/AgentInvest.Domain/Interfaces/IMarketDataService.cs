namespace AgentInvest.Domain.Interfaces;

public interface IMarketDataService
{
    Task<Quote?> GetQuoteAsync(string ticker, CancellationToken ct = default);
    Task<IEnumerable<Quote>> GetQuotesAsync(IEnumerable<string> tickers, CancellationToken ct = default);
    Task<IEnumerable<HistoricalPrice>> GetHistoricalPricesAsync(string ticker, DateTime from, DateTime to, CancellationToken ct = default);
}

public record Quote(
    string Ticker,
    string Name,
    decimal Price,
    decimal Change,
    decimal ChangePercent,
    decimal? Open,
    decimal? High,
    decimal? Low,
    decimal? PreviousClose,
    long? Volume,
    DateTime UpdatedAt
);

public record HistoricalPrice(
    DateTime Date,
    decimal Open,
    decimal High,
    decimal Low,
    decimal Close,
    decimal AdjustedClose,
    long Volume
);
