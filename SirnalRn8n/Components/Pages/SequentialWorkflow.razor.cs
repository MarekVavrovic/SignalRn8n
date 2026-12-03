using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using SirnalRn8n.Features.Chat;

namespace SirnalRn8n.Components.Pages
{
    public partial class SequentialWorkflow : IAsyncDisposable
    {
        [Inject] private IN8nClient N8n { get; set; } = default!;
        [Inject] private NavigationManager Nav { get; set; } = default!;

        private readonly string sessionId = Guid.NewGuid().ToString("N");
        private HubConnection? hubConnection;

        private List<ChatMessage> Messages { get; set; } = new();
        private bool IsSending { get; set; }
        private string? StatusMessage { get; set; }

        protected override async Task OnInitializedAsync()
        {
            hubConnection = new HubConnectionBuilder()
                .WithUrl(Nav.ToAbsoluteUri("/updateHub"))
                .WithAutomaticReconnect()
                .Build();

            hubConnection.On<string>("ReceivedMessage", reply =>
            {
                Messages.Add(new ChatMessage(reply, false, DateTime.Now));
                InvokeAsync(StateHasChanged);
            });

            // After an automatic reconnect we have a new ConnectionId, so join the group again
            hubConnection.Reconnected += _ => hubConnection.InvokeAsync("Register", sessionId);

            await hubConnection.StartAsync();
            await hubConnection.InvokeAsync("Register", sessionId);
        }

        private async Task SendAsync(string text)
        {
            IsSending = true;
            StatusMessage = null;
            Messages.Add(new ChatMessage(System.Net.WebUtility.HtmlEncode(text), true, DateTime.Now));

            try
            {
                var (ok, error) = await N8n.SendAsync(text, sessionId);
                if (!ok)
                {
                    Messages.Add(new ChatMessage(System.Net.WebUtility.HtmlEncode($"Error: {error}"), false, DateTime.Now));
                    StatusMessage = "Failed to send message. See history for details.";
                }
            }
            catch (Exception ex)
            {
                Messages.Add(new ChatMessage(System.Net.WebUtility.HtmlEncode($"Exception: {ex.Message}"), false, DateTime.Now));
                StatusMessage = "Network or server error occurred.";
            }
            finally
            {
                IsSending = false;
            }
        }

        private void Clear()
        {
            Messages.Clear();
            StatusMessage = null;
        }

        public async ValueTask DisposeAsync()
        {
            if (hubConnection is not null)
                await hubConnection.DisposeAsync();
        }
    }
}
