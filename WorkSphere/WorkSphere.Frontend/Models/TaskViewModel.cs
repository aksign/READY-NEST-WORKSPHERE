using System.ComponentModel.DataAnnotations;

namespace WorkSphere.Frontend.Models
{
    public class TaskViewModel
    {
        public int TaskId { get; set; }

        [Required(ErrorMessage = "Task title is required.")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public string Status { get; set; } = "To Do";

        public DateTime CreatedAt { get; set; }

        public DateTime? DueDate { get; set; }
    }
}