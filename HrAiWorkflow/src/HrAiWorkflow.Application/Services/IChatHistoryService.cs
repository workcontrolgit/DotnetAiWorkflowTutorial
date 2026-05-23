using HrAiWorkflow.Core.Entities;

namespace HrAiWorkflow.Application.Services;

public interface IChatHistoryService
{
    Task<ChatSession> CreateSessionAsync(string userId);
    Task SaveMessageAsync(Guid sessionId, string role, string content);
    Task<IReadOnlyList<ChatSession>> GetSessionsAsync(string userId);
    Task<IReadOnlyList<ChatMessage>> GetMessagesAsync(Guid sessionId);
    Task UpdateTitleAsync(Guid sessionId, string title);
}
