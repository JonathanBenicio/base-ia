using System.Text.Json;
using AgentInvest.Domain.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace AgentInvest.Infrastructure.Cache;

public class RedisChatHistoryService : IChatHistoryService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<RedisChatHistoryService> _logger;
    private const int MaxMessages = 20;
    private static readonly TimeSpan SessionTtl = TimeSpan.FromMinutes(30);
    private static string GetKey(string sessionId) => $"chat:history:{sessionId}";

    public RedisChatHistoryService(IDistributedCache cache, ILogger<RedisChatHistoryService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ChatHistoryMessage>> GetHistoryAsync(string sessionId, CancellationToken ct = default)
    {
        try
        {
            var json = await _cache.GetStringAsync(GetKey(sessionId), ct);
            if (string.IsNullOrEmpty(json)) return Array.Empty<ChatHistoryMessage>();
            return JsonSerializer.Deserialize<List<ChatHistoryMessage>>(json) ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting chat history for {SessionId}", sessionId);
            return Array.Empty<ChatHistoryMessage>();
        }
    }

    public async Task AddMessageAsync(string sessionId, string role, string content, CancellationToken ct = default)
    {
        try
        {
            var history = (await GetHistoryAsync(sessionId, ct)).ToList();
            history.Add(new ChatHistoryMessage(role, content, DateTime.UtcNow));
            if (history.Count > MaxMessages) history = history.Skip(history.Count - MaxMessages).ToList();
            var json = JsonSerializer.Serialize(history);
            await _cache.SetStringAsync(GetKey(sessionId), json, new DistributedCacheEntryOptions { SlidingExpiration = SessionTtl }, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding message to {SessionId}", sessionId);
        }
    }

    public async Task ClearHistoryAsync(string sessionId, CancellationToken ct = default)
    {
        try
        {
            await _cache.RemoveAsync(GetKey(sessionId), ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing history for {SessionId}", sessionId);
        }
    }
}
