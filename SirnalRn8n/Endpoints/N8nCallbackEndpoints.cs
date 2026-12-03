
using System.Text.Json;
using Microsoft.AspNetCore.SignalR;
using SirnalRn8n.Features.Chat;
using SirnalRn8n.Hubs;

namespace SirnalRn8n.Endpoints;

public static class N8nCallbackEndpoints
{
    public static void MapN8nCallbackEndpoints(this WebApplication app)
    {
        app.MapPost("/webhook/update", async (
            JsonElement body,
            HttpContext ctx,
            IConfiguration config,
            IHtmlNormalizer normalizer,
            IHubContext<UpdateHub> hub) =>
        {
            var expected = config["N8n:CallbackSecret"];
            var provided = ctx.Request.Headers["X-Callback-Secret"].ToString();

            if (string.IsNullOrEmpty(expected) || provided != expected)
                return Results.Unauthorized();

            if (!body.TryGetProperty("reply", out var r) || string.IsNullOrWhiteSpace(r.GetString()))
                return Results.BadRequest("No 'reply' property found");

            if (!body.TryGetProperty("sessionId", out var s) ||
                !Guid.TryParse(s.GetString(), out _))
                return Results.BadRequest("Missing or invalid 'sessionId'");

            var clean = normalizer.Normalize(r.GetString());

            await hub.Clients.Group(s.GetString()!).SendAsync("ReceivedMessage", clean);
          
            return Results.Ok(new { Status = "Update pushed to session" });
        });
    }
}
