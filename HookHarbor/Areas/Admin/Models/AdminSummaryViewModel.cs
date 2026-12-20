namespace HookHarbor.Areas.Admin.Models
{
    public class AdminSummaryViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalProjects { get; set; }
        public int TotalEndpoints { get; set; }
        public int TotalEvents { get; set; }
        public int PendingDeliveries { get; set; }
        public int DeliveredDeliveries { get; set; }
        public int FailedDeliveries { get; set; }
    }
}