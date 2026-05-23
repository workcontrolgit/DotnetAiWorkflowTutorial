using Microsoft.AspNetCore.SignalR;

namespace HrAiWorkflow.Web.Hubs;

public class NotificationHub : Hub
{
    // Clients call JoinGroup on connect to receive their user's notifications
    public async Task JoinUserGroup(string userId) =>
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
}
