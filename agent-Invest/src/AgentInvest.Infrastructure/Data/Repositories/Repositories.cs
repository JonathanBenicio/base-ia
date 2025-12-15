using AgentInvest.Domain.Entities;
using AgentInvest.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgentInvest.Infrastructure.Data.Repositories;

public class PortfolioRepository : IPortfolioRepository
{
    private readonly AppDbContext _context;

    public PortfolioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Portfolio?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Portfolios
            .Include(p => p.Assets)
            .Include(p => p.Alerts)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<Portfolio?> GetByUserIdAsync(string userId, CancellationToken ct = default)
    {
        return await _context.Portfolios
            .Include(p => p.Assets)
            .Include(p => p.Alerts)
            .FirstOrDefaultAsync(p => p.UserId == userId, ct);
    }

    public async Task<Portfolio> CreateAsync(Portfolio portfolio, CancellationToken ct = default)
    {
        _context.Portfolios.Add(portfolio);
        await _context.SaveChangesAsync(ct);
        return portfolio;
    }

    public async Task UpdateAsync(Portfolio portfolio, CancellationToken ct = default)
    {
        portfolio.UpdatedAt = DateTime.UtcNow;
        _context.Portfolios.Update(portfolio);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var portfolio = await _context.Portfolios.FindAsync(new object[] { id }, ct);
        if (portfolio != null)
        {
            _context.Portfolios.Remove(portfolio);
            await _context.SaveChangesAsync(ct);
        }
    }
}

public class AssetRepository : IAssetRepository
{
    private readonly AppDbContext _context;

    public AssetRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Asset?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Assets
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<Asset?> GetByTickerAsync(Guid portfolioId, string ticker, CancellationToken ct = default)
    {
        return await _context.Assets
            .FirstOrDefaultAsync(a => a.PortfolioId == portfolioId && a.Ticker == ticker.ToUpper(), ct);
    }

    public async Task<IEnumerable<Asset>> GetByPortfolioIdAsync(Guid portfolioId, CancellationToken ct = default)
    {
        return await _context.Assets
            .Where(a => a.PortfolioId == portfolioId)
            .Include(a => a.Transactions)
            .ToListAsync(ct);
    }

    public async Task<Asset> CreateAsync(Asset asset, CancellationToken ct = default)
    {
        asset.Ticker = asset.Ticker.ToUpper();
        _context.Assets.Add(asset);
        await _context.SaveChangesAsync(ct);
        return asset;
    }

    public async Task UpdateAsync(Asset asset, CancellationToken ct = default)
    {
        asset.UpdatedAt = DateTime.UtcNow;
        _context.Assets.Update(asset);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var asset = await _context.Assets.FindAsync(new object[] { id }, ct);
        if (asset != null)
        {
            _context.Assets.Remove(asset);
            await _context.SaveChangesAsync(ct);
        }
    }
}

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Transaction>> GetByAssetIdAsync(Guid assetId, CancellationToken ct = default)
    {
        return await _context.Transactions
            .Where(t => t.AssetId == assetId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Transaction>> GetByPortfolioIdAsync(
        Guid portfolioId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var query = _context.Transactions
            .Include(t => t.Asset)
            .Where(t => t.Asset.PortfolioId == portfolioId);

        if (from.HasValue)
            query = query.Where(t => t.TransactionDate >= from.Value);
        
        if (to.HasValue)
            query = query.Where(t => t.TransactionDate <= to.Value);

        return await query.OrderByDescending(t => t.TransactionDate).ToListAsync(ct);
    }

    public async Task<Transaction> CreateAsync(Transaction transaction, CancellationToken ct = default)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync(ct);
        return transaction;
    }
}

public class AlertRepository : IAlertRepository
{
    private readonly AppDbContext _context;

    public AlertRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Alert?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Alerts.FindAsync(new object[] { id }, ct);
    }

    public async Task<IEnumerable<Alert>> GetActiveAlertsAsync(CancellationToken ct = default)
    {
        return await _context.Alerts
            .Where(a => a.IsActive && !a.IsTriggered)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Alert>> GetByPortfolioIdAsync(Guid portfolioId, CancellationToken ct = default)
    {
        return await _context.Alerts
            .Where(a => a.PortfolioId == portfolioId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<Alert> CreateAsync(Alert alert, CancellationToken ct = default)
    {
        alert.Ticker = alert.Ticker.ToUpper();
        _context.Alerts.Add(alert);
        await _context.SaveChangesAsync(ct);
        return alert;
    }

    public async Task UpdateAsync(Alert alert, CancellationToken ct = default)
    {
        _context.Alerts.Update(alert);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var alert = await _context.Alerts.FindAsync(new object[] { id }, ct);
        if (alert != null)
        {
            _context.Alerts.Remove(alert);
            await _context.SaveChangesAsync(ct);
        }
    }
}
