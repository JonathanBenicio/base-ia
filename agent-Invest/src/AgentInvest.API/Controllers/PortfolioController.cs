using AgentInvest.Domain.Entities;
using AgentInvest.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgentInvest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly IPortfolioRepository _portfolioRepo;
    private readonly IAssetRepository _assetRepo;
    private readonly ITransactionRepository _transactionRepo;
    private readonly IMarketDataService _marketDataService;

    public PortfolioController(
        IPortfolioRepository portfolioRepo,
        IAssetRepository assetRepo,
        ITransactionRepository transactionRepo,
        IMarketDataService marketDataService)
    {
        _portfolioRepo = portfolioRepo;
        _assetRepo = assetRepo;
        _transactionRepo = transactionRepo;
        _marketDataService = marketDataService;
    }

    /// <summary>
    /// Obtém o portfólio do usuário
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string userId = "default-user", CancellationToken ct = default)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId, ct);
        
        if (portfolio == null)
        {
            // Criar portfólio padrão
            portfolio = new Portfolio
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Name = "Meu Portfólio"
            };
            await _portfolioRepo.CreateAsync(portfolio, ct);
        }

        // Atualizar preços
        if (portfolio.Assets.Any())
        {
            var tickers = portfolio.Assets.Select(a => a.Ticker);
            var quotes = await _marketDataService.GetQuotesAsync(tickers, ct);
            var quoteDict = quotes.ToDictionary(q => q.Ticker, q => q.Price);

            foreach (var asset in portfolio.Assets)
            {
                if (quoteDict.TryGetValue(asset.Ticker, out var price))
                    asset.CurrentPrice = price;
            }
        }

        return Ok(portfolio);
    }

    /// <summary>
    /// Adiciona um ativo ao portfólio
    /// </summary>
    [HttpPost("assets")]
    public async Task<IActionResult> AddAsset([FromBody] AddAssetRequest request, CancellationToken ct)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(request.UserId ?? "default-user", ct);
        
        if (portfolio == null)
            return NotFound("Portfólio não encontrado");

        var existingAsset = await _assetRepo.GetByTickerAsync(portfolio.Id, request.Ticker, ct);
        
        if (existingAsset != null)
        {
            // Atualizar preço médio
            var totalQty = existingAsset.Quantity + request.Quantity;
            var totalValue = (existingAsset.Quantity * existingAsset.AveragePrice) + 
                            (request.Quantity * request.Price);
            
            existingAsset.Quantity = totalQty;
            existingAsset.AveragePrice = totalValue / totalQty;
            
            await _assetRepo.UpdateAsync(existingAsset, ct);
            return Ok(existingAsset);
        }

        var asset = new Asset
        {
            Id = Guid.NewGuid(),
            PortfolioId = portfolio.Id,
            Ticker = request.Ticker.ToUpper(),
            Name = request.Name ?? request.Ticker,
            Type = request.Type,
            Sector = request.Sector ?? "Outros",
            Quantity = request.Quantity,
            AveragePrice = request.Price
        };

        await _assetRepo.CreateAsync(asset, ct);
        return Created($"/api/portfolio/assets/{asset.Id}", asset);
    }

    /// <summary>
    /// Remove um ativo do portfólio
    /// </summary>
    [HttpDelete("assets/{id}")]
    public async Task<IActionResult> RemoveAsset(Guid id, CancellationToken ct)
    {
        await _assetRepo.DeleteAsync(id, ct);
        return NoContent();
    }

    /// <summary>
    /// Registra uma transação
    /// </summary>
    [HttpPost("transactions")]
    public async Task<IActionResult> AddTransaction([FromBody] AddTransactionRequest request, CancellationToken ct)
    {
        var asset = await _assetRepo.GetByIdAsync(request.AssetId, ct);
        if (asset == null)
            return NotFound("Ativo não encontrado");

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            AssetId = request.AssetId,
            Type = request.Type,
            Quantity = request.Quantity,
            Price = request.Price,
            Fees = request.Fees,
            TransactionDate = request.Date ?? DateTime.UtcNow,
            Notes = request.Notes
        };

        await _transactionRepo.CreateAsync(transaction, ct);

        // Atualizar ativo
        if (request.Type == TransactionType.Buy)
        {
            var totalQty = asset.Quantity + request.Quantity;
            var totalValue = (asset.Quantity * asset.AveragePrice) + (request.Quantity * request.Price);
            asset.Quantity = totalQty;
            asset.AveragePrice = totalValue / totalQty;
        }
        else if (request.Type == TransactionType.Sell)
        {
            asset.Quantity -= request.Quantity;
        }

        await _assetRepo.UpdateAsync(asset, ct);

        return Created($"/api/portfolio/transactions/{transaction.Id}", transaction);
    }

    /// <summary>
    /// Lista transações
    /// </summary>
    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] string userId = "default-user",
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        CancellationToken ct = default)
    {
        var portfolio = await _portfolioRepo.GetByUserIdAsync(userId, ct);
        if (portfolio == null)
            return NotFound("Portfólio não encontrado");

        var transactions = await _transactionRepo.GetByPortfolioIdAsync(portfolio.Id, from, to, ct);
        return Ok(transactions);
    }
}

public record AddAssetRequest(
    string Ticker,
    decimal Quantity,
    decimal Price,
    AssetType Type,
    string? Name = null,
    string? Sector = null,
    string? UserId = null
);

public record AddTransactionRequest(
    Guid AssetId,
    TransactionType Type,
    decimal Quantity,
    decimal Price,
    decimal? Fees = null,
    DateTime? Date = null,
    string? Notes = null
);
