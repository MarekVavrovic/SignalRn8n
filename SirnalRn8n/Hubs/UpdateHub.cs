namespace SirnalRn8n.Hubs
{
    using Microsoft.AspNetCore.SignalR;
    public class UpdateHub:Hub
    {
        // This hub is used to push updates to connected clients.
        // Clients can listen for the "ReceivedMessage" event to receive updates.
    }
}
