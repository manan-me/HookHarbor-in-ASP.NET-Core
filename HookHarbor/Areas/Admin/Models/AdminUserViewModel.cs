namespace HookHarbor.Areas.Admin.Models
{
    public class AdminUserViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;
        public bool IsDisabled { get; set; }
        public bool IsCurrentUser { get; set; }
    }
}
