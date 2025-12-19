using System.Net.Http.Json;
using System.Text.Json;
using AgentInvest.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AgentInvest.Infrastructure.ExternalServices;

/// <summary>
/// Serviço de dados de mercado usando BRAPI (ações brasileiras)
/// https://brapi.dev/
/// </summary>
public class BrapiMarketDataService : IMarketDataService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BrapiMarketDataService> _logger;
    private readonly string? _token;
    private readonly JsonSerializerOptions _jsonOptions = new() 
    { 
        PropertyNameCaseInsensitive = true,
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
    };

    public BrapiMarketDataService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<BrapiMarketDataService> logger)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://brapi.dev/api/");
        _logger = logger;
        _token = configuration["Brapi:Token"];
        
        // Configurar Authorization header com Bearer token
        if (!string.IsNullOrEmpty(_token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
        }
    }

    public async Task<Quote?> GetQuoteAsync(string ticker, CancellationToken ct = default)
    {
        try
        {
            var url = $"quote/{ticker}";

            var response = await _httpClient.GetFromJsonAsync<BrapiResponse>(url, _jsonOptions, ct);
            var result = response?.Results?.FirstOrDefault();

            if (result == null) return null;

            return new Quote(
                Ticker: result.Symbol,
                Name: result.LongName ?? result.ShortName ?? result.Symbol,
                Price: result.RegularMarketPrice,
                Change: result.RegularMarketChange,
                ChangePercent: result.RegularMarketChangePercent,
                Open: result.RegularMarketOpen,
                High: result.RegularMarketDayHigh,
                Low: result.RegularMarketDayLow,
                PreviousClose: result.RegularMarketPreviousClose,
                Volume: result.RegularMarketVolume,
                UpdatedAt: ParseBrapiDate(result.RegularMarketTime)
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching quote for {Ticker}", ticker);
            return null;
        }
    }

    public async Task<IEnumerable<Quote>> GetQuotesAsync(IEnumerable<string> tickers, CancellationToken ct = default)
    {
        if (tickers == null || !tickers.Any())
            return Enumerable.Empty<Quote>();

        var tickerList = string.Join(",", tickers);
        
        try
        {
            var url = $"quote/{tickerList}";

            var response = await _httpClient.GetFromJsonAsync<BrapiResponse>(url, _jsonOptions, ct);
            
            if (response?.Results == null)
                return Enumerable.Empty<Quote>();

            return response.Results.Select(r => new Quote(
                Ticker: r.Symbol,
                Name: r.LongName ?? r.ShortName ?? r.Symbol,
                Price: r.RegularMarketPrice,
                Change: r.RegularMarketChange,
                ChangePercent: r.RegularMarketChangePercent,
                Open: r.RegularMarketOpen,
                High: r.RegularMarketDayHigh,
                Low: r.RegularMarketDayLow,
                PreviousClose: r.RegularMarketPreviousClose,
                Volume: r.RegularMarketVolume,
                UpdatedAt: ParseBrapiDate(r.RegularMarketTime)
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching quotes for {Tickers}", tickerList);
            return Enumerable.Empty<Quote>();
        }
    }

    public async Task<IEnumerable<HistoricalPrice>> GetHistoricalPricesAsync(
        string ticker, DateTime from, DateTime to, CancellationToken ct = default)
    {
        try
        {
            var days = (to - from).Days;
            var range = days switch
            {
                <= 5 => "5d",
                <= 30 => "1mo",
                <= 90 => "3mo",
                <= 180 => "6mo",
                <= 365 => "1y",
                _ => "2y"
            };

            var url = $"quote/{ticker}?range={range}&interval=1d";

            var response = await _httpClient.GetFromJsonAsync<BrapiResponse>(url, _jsonOptions, ct);
            var result = response?.Results?.FirstOrDefault();

            if (result?.HistoricalDataPrice == null)
                return Enumerable.Empty<HistoricalPrice>();

            var fromTimestamp = new DateTimeOffset(from).ToUnixTimeSeconds();
            var toTimestamp = new DateTimeOffset(to).ToUnixTimeSeconds();

            return result.HistoricalDataPrice
                .Where(h => h.Date >= fromTimestamp && h.Date <= toTimestamp)
                .Select(h => new HistoricalPrice(
                    Date: DateTimeOffset.FromUnixTimeSeconds(h.Date).DateTime,
                    Open: h.Open,
                    High: h.High,
                    Low: h.Low,
                    Close: h.Close,
                    AdjustedClose: h.AdjustedClose,
                    Volume: h.Volume
                ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching historical prices for {Ticker}", ticker);
            return Enumerable.Empty<HistoricalPrice>();
        }
    }

    // DTOs para deserialização
    private class BrapiResponse
    {
        public List<BrapiQuote>? Results { get; set; }
    }

    private class BrapiQuote
    {
        public string Symbol { get; set; } = "";
        public string? ShortName { get; set; }
        public string? LongName { get; set; }
        public decimal RegularMarketPrice { get; set; }
        public decimal RegularMarketChange { get; set; }
        public decimal RegularMarketChangePercent { get; set; }
        public decimal RegularMarketOpen { get; set; }
        public decimal RegularMarketDayHigh { get; set; }
        public decimal RegularMarketDayLow { get; set; }
        public decimal RegularMarketPreviousClose { get; set; }
        public long RegularMarketVolume { get; set; }
        public string RegularMarketTime { get; set; } = "";
        public List<BrapiHistoricalPrice>? HistoricalDataPrice { get; set; }
    }

    private static DateTime ParseBrapiDate(string dateStr)
    {
        if (long.TryParse(dateStr, out var unixTime))
            return DateTimeOffset.FromUnixTimeSeconds(unixTime).DateTime;

        if (DateTime.TryParse(dateStr, out var dateTime))
            return dateTime;

        return DateTime.UtcNow;
    }

    private class BrapiHistoricalPrice
    {
        public long Date { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public decimal AdjustedClose { get; set; }
        public long Volume { get; set; }
    }
}
