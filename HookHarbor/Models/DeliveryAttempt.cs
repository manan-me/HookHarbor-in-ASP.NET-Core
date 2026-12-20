namespace HookHarbor.Models
{
    public class DeliveryAttempt
    {
        public int Id { get; set; }
        public int DeliveryId { get; set; }
        public int? StatusCode { get; set; }
        public string? ResponseBody { get; set; }
        public int LatencyMs { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime AttemptedAt { get; set; }
    }
}
