using System.ComponentModel.DataAnnotations;

namespace WorkSphere.Frontend.Models
{
    public class TaskCommentViewModel
    {
        public int CommentId { get; set; }

        [Required]
        public int TaskId { get; set; }

        public string TaskTitle { get; set; } = string.Empty;

        [Required]
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Comment is required.")]
        [StringLength(1000, MinimumLength = 1)]
        public string CommentText { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}