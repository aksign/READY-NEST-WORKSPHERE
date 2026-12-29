namespace WorkSphere.Frontend.Models
{
    public class ProjectMemberViewModel
    {
        public int ProjectMemberId { get; set; }

        public int ProjectId { get; set; }

        public string ProjectName { get; set; } = string.Empty;

        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public DateTime JoinedAt { get; set; }
    }
}