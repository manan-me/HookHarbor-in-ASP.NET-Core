namespace HookHarbor.Models
{
    public class Delivery
    {
        public int Id { get; set; }

        public int EventId { get; set; }

        public int EndpointId { get; set; }

        public string Status { get; set; } = "Pending";

        public int AttemptCount { get; set; }

        public DateTime? NextRetryAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}