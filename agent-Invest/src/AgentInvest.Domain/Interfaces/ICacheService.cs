namespace AgentInvest.Domain.Interfaces;

/// <summary>
/// Interface para serviço de cache distribuído.
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Obtém um valor do cache.
    /// </summary>
    /// <typeparam name="T">Tipo do valor.</typeparam>
    /// <param name="key">Chave do cache.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Valor do cache ou null se não existir.</returns>
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Define um valor no cache.
    /// </summary>
    /// <typeparam name="T">Tipo do valor.</typeparam>
    /// <param name="key">Chave do cache.</param>
    /// <param name="value">Valor a ser armazenado.</param>
    /// <param name="expiration">Tempo de expiração.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Remove um valor do cache.
    /// </summary>
    /// <param name="key">Chave do cache.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém um valor do cache ou executa a factory se não existir.
    /// </summary>
    /// <typeparam name="T">Tipo do valor.</typeparam>
    /// <param name="key">Chave do cache.</param>
    /// <param name="factory">Função para criar o valor se não existir no cache.</param>
    /// <param name="expiration">Tempo de expiração.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Valor do cache ou o resultado da factory.</returns>
    Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Verifica se uma chave existe no cache.
    /// </summary>
    /// <param name="key">Chave do cache.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>True se a chave existir.</returns>
    Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default);
}
