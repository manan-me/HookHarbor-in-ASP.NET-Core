namespace HookHarbor.Models
{
    public class DueDeliveryDto
    {
        public int DeliveryId { get; set; }
        public int EventId { get; set; }
        public int EndpointId { get; set; }
        public int AttemptCount { get; set; }
        public string Payload { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string SigningSecret { get; set; } = string.Empty;

        public string OwnerId { get; set; } = string.Empty;

    }
}
