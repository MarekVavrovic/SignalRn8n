using Microsoft.Extensions.Options;
using SirnalRn8n.Options;

namespace SirnalRn8n.Features.Chat
{
    public class N8nClient(HttpClient http, IOptions<N8nOptions> opts) : IN8nClient
    {
        public async Task<(bool Ok, string? Error)> SendAsync(string message, string sessionId, CancellationToken ct = default)
        {
            var payload = new { message, sessionId };
            var resp = await http.PostAsJsonAsync(opts.Value.WebhookUrl, payload, ct);

            return resp.IsSuccessStatusCode
                ? (true, null)
                : (false, $"{(int)resp.StatusCode} {await resp.Content.ReadAsStringAsync(ct)}");
        }
    }
}
