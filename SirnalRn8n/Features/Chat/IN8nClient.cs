

namespace SirnalRn8n.Features.Chat
{    
    public interface IN8nClient
    {
        Task<(bool Ok, string? Error)> SendAsync(string message, string sessionId, CancellationToken ct = default);
    }


}
