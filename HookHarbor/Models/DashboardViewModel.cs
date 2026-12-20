namespace HookHarbor.Models
{
    public class DashboardViewModel
    {
        public int TotalEvents { get; set; }
        public int Delivered { get; set; }
        public int Failed { get; set; }
        public int Pending { get; set; }
        public double? SuccessRate { get; set; }
        public double? AvgLatencyMs { get; set; }
        public List<DailyVolume> DailyVolume { get; set; } = new();
    }

    public class DailyVolume
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
    }
}
