using HrAiWorkflow.Application.Services;
using HrAiWorkflow.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HrAiWorkflow.Infrastructure.Services;

public class ChatHistoryService(HrDbContext db) : IChatHistoryService
{
    public async Task<ChatSession> CreateSessionAsync(string userId)
    {
        var session = new ChatSession { UserId = userId };
        db.ChatSessions.Add(session);
        await db.SaveChangesAsync();
        return session;
    }

    public async Task SaveMessageAsync(Guid sessionId, string role, string content)
    {
        db.ChatMessages.Add(new ChatMessage
        {
            SessionId = sessionId,
            Role = role,
            Content = content
        });
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ChatSession>> GetSessionsAsync(string userId) =>
        await db.ChatSessions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

    public async Task<IReadOnlyList<ChatMessage>> GetMessagesAsync(Guid sessionId) =>
        await db.ChatMessages
            .Where(m => m.SessionId == sessionId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

    public async Task UpdateTitleAsync(Guid sessionId, string title)
    {
        await db.ChatSessions
            .Where(s => s.Id == sessionId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Title, title));
    }
}
