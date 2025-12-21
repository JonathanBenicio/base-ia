namespace AgentInvest.Domain.Interfaces;

public interface IChatHistoryService
{
    Task<IReadOnlyList<ChatHistoryMessage>> GetHistoryAsync(string sessionId, CancellationToken ct = default);
    Task AddMessageAsync(string sessionId, string role, string content, CancellationToken ct = default);
    Task ClearHistoryAsync(string sessionId, CancellationToken ct = default);
}

public record ChatHistoryMessage(string Role, string Content, DateTime Timestamp);
