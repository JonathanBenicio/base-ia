using AgentInvest.Domain.Entities;

namespace AgentInvest.Domain.Interfaces;

public interface IPortfolioRepository
{
    Task<Portfolio?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Portfolio?> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<Portfolio> CreateAsync(Portfolio portfolio, CancellationToken ct = default);
    Task UpdateAsync(Portfolio portfolio, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IAssetRepository
{
    Task<Asset?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Asset?> GetByTickerAsync(Guid portfolioId, string ticker, CancellationToken ct = default);
    Task<IEnumerable<Asset>> GetByPortfolioIdAsync(Guid portfolioId, CancellationToken ct = default);
    Task<Asset> CreateAsync(Asset asset, CancellationToken ct = default);
    Task UpdateAsync(Asset asset, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface ITransactionRepository
{
    Task<IEnumerable<Transaction>> GetByAssetIdAsync(Guid assetId, CancellationToken ct = default);
    Task<IEnumerable<Transaction>> GetByPortfolioIdAsync(Guid portfolioId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
    Task<Transaction> CreateAsync(Transaction transaction, CancellationToken ct = default);
}

public interface IAlertRepository
{
    Task<Alert?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Alert>> GetActiveAlertsAsync(CancellationToken ct = default);
    Task<IEnumerable<Alert>> GetByPortfolioIdAsync(Guid portfolioId, CancellationToken ct = default);
    Task<Alert> CreateAsync(Alert alert, CancellationToken ct = default);
    Task UpdateAsync(Alert alert, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
