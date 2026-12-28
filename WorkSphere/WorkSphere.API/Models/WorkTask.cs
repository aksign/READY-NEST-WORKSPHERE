using System.ComponentModel.DataAnnotations;

namespace WorkSphere.API.Models
{
    public class WorkTask
    {
        [Key]
        public int TaskId { get; set; }
        [Required(ErrorMessage = "Task title is required.")]
        [StringLength(100,MinimumLength=3, ErrorMessage = "Title must be between 3 and 100 characters.")]
        public string Title { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; }
        [Required]
        [RegularExpression("^(To Do|In Progress|Completed)$",
            ErrorMessage = "Status must be To Do, In Progress, or Completed.")]
        public string Status { get; set; } = "To Do";
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
