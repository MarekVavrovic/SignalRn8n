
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
            if (string.IsNullOrEmpty(expected) ||
                ctx.Request.Headers["X-Callback-Secret"] != expected)
                return Results.Unauthorized();

            if (!body.TryGetProperty("reply", out var r) ||
                string.IsNullOrWhiteSpace(r.GetString()))
                return Results.BadRequest("No 'reply' property found");

            var clean = normalizer.Normalize(r.GetString());
            await hub.Clients.All.SendAsync("ReceivedMessage", clean);

            return Results.Ok(new { Status = "Update pushed to clients" });
        });
    }
}
