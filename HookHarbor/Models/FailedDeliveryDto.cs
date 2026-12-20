namespace HookHarbor.Models
{
    public class FailedDeliveryDto
    {
        public int DeliveryId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string EndpointUrl { get; set; } = string.Empty;
        public int AttemptCount { get; set; }
        public int? LastStatusCode { get; set; }
        public DateTime? LastAttemptAt { get; set; }
    }
}
