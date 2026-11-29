using Microsoft.AspNetCore.Identity;



namespace HookHarbor.Models;

    public class ApplicationUser : IdentityUser
    {
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    }

