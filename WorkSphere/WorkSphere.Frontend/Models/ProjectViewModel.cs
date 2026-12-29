using System.ComponentModel.DataAnnotations;

namespace WorkSphere.Frontend.Models
{
    public class ProjectViewModel
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Project name is required.")]
        [StringLength(100, MinimumLength = 3)]
        public string ProjectName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public string Status { get; set; } = "Planning";

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}