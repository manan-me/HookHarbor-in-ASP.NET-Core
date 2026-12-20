namespace HookHarbor.Models
{
    public class DeliveryLogFilter
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public int? EndpointId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    }

    public class DeliveryLogRow
    {
        public int DeliveryId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string EndpointUrl { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int AttemptCount { get; set; }
        public int? LastStatusCode { get; set; }
        public int? LastLatencyMs { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DeliveryLogDetails
    {
        public int DeliveryId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string? IdempotencyKey { get; set; }
        public string EndpointUrl { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int AttemptCount { get; set; }
        public DateTime? NextRetryAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Payload { get; set; } = string.Empty;
        public List<DeliveryAttempt> Attempts { get; set; } = new();
    }

    public class EndpointOptionDto
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
