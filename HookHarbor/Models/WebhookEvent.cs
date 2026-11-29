namespace HookHarbor.Models
{
    public class WebhookEvent
    {
        public int Id { get; set; }

        public int ProjectId { get; set; }

        public string EventType { get; set; } = string.Empty;

        public string Payload { get; set; } = string.Empty;

        public string IdempotencyKey { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}