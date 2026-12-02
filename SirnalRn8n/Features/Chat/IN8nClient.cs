using Microsoft.Extensions.Options;
using SirnalRn8n.Options;

namespace SirnalRn8n.Features.Chat
{
    public interface IN8nClient
    {
        Task<(bool Ok, string? Error)> SendAsync(ChatRequest request, CancellationToken ct = default);
    }

    public class N8nClient(HttpClient http, IOptions<N8nOptions> opts) : IN8nClient
    {
        public async Task<(bool, string?)> SendAsync(ChatRequest request, CancellationToken ct = default)
        {
            var resp = await http.PostAsJsonAsync(opts.Value.WebhookUrl, request, ct);
            return resp.IsSuccessStatusCode
                ? (true, null)
                : (false, $"{(int)resp.StatusCode} {await resp.Content.ReadAsStringAsync(ct)}");
        }
    }

}
