using HrAiWorkflow.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace HrAiWorkflow.Web.Services;

public class NotificationService(IHubContext<NotificationHub> hub)
{
    public async Task NotifyUserAsync(string userId, string message, Guid? draftId = null)
    {
        await hub.Clients.Group($"user-{userId}")
            .SendAsync("ReceiveNotification", message, draftId);
    }
}
