namespace SirnalRn8n.Hubs
{
    using Microsoft.AspNetCore.SignalR;
    public class UpdateHub:Hub
    {
        // Called by the client after connecting (and after every reconnect)
        public async Task Register(string sessionId)
        {
            if (!Guid.TryParse(sessionId, out _))
                throw new HubException("Invalid session id.");

            await Groups.AddToGroupAsync(Context.ConnectionId, sessionId);
        }
    }
}
