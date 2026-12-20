namespace HookHarbor.Areas.Admin.Models
{
    public class AdminProjectViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;
        public int EndpointCount { get; set; }
        public int ApiKeyCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
