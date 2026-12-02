using System.ComponentModel.DataAnnotations;

namespace SirnalRn8n.Features.Chat
{
    public class ChatRequest
    {
        [Required(ErrorMessage = "Message is required.")]
        public string? Message { get; set; }
    }
}
