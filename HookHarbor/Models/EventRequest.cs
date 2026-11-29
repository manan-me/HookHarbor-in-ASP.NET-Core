using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace HookHarbor.Models
{
    public class EventRequest
    {
        [Required]
        [StringLength(100)]
        public string EventType { get; set; } = string.Empty;

        public JsonElement Payload { get; set; }
    }
}