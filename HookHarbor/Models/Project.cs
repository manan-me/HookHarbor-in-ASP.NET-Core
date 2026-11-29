using System.ComponentModel.DataAnnotations;

namespace HookHarbor.Models
{
    public class Project
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
