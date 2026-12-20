using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HookHarbor.Models
{
    public class WebEndpoint
    {


        public int Id { get; set; }

        public int ProjectId { get; set; }

        [Required]
        [RegularExpression(@"^https?://.+", ErrorMessage = "URL must start with http:// or https://")]
        public string Url { get; set; } = string.Empty;


        [ValidateNever]
        public string SigningSecret { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string EventTypes { get; set; } = string.Empty;

        public bool IsEnabled { get; set; } = true;
        
        public DateTime CreatedAt { get; set; }
    }
}
