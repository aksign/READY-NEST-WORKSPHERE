
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using WorkSphere.API.Data;
using WorkSphere.API.Models;

namespace WorkSphere.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
   
    public class ProjectMembersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProjectMembersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ProjectMembers
        [HttpGet]
        public async Task<IActionResult> GetProjectMembers()
        {
            var members = await _context.ProjectMembers
                .Include(pm => pm.Project)
                .Include(pm => pm.User)
                .Select(pm => new
                {
                    pm.ProjectMemberId,
                    pm.ProjectId,
                    ProjectName = pm.Project!.ProjectName,
                    pm.UserId,
                    UserName = pm.User!.FullName,
                    pm.JoinedAt
                })
                .ToListAsync();

            return Ok(members);
        }

        // GET: api/ProjectMembers/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProjectMember(int id)
        {
            var member = await _context.ProjectMembers
                .Include(pm => pm.Project)
                .Include(pm => pm.User)
                .Where(pm => pm.ProjectMemberId == id)
                .Select(pm => new
                {
                    pm.ProjectMemberId,
                    pm.ProjectId,
                    ProjectName = pm.Project!.ProjectName,
                    pm.UserId,
                    UserName = pm.User!.FullName,
                    pm.JoinedAt
                })
                .FirstOrDefaultAsync();

            if (member == null)
                return NotFound("Project member not found.");

            return Ok(member);
        }

        // POST: api/ProjectMembers
        [Authorize(Roles = "Administrator,Project Manager")]
        [HttpPost]
        public async Task<IActionResult> AddProjectMember(
            ProjectMemberRequest request)
        {
            var projectExists = await _context.Projects
                .AnyAsync(p => p.ProjectId == request.ProjectId);

            if (!projectExists)
                return NotFound("Project not found.");

            var userExists = await _context.Users
                .AnyAsync(u => u.UserId == request.UserId);

            if (!userExists)
                return NotFound("User not found.");

            var alreadyMember = await _context.ProjectMembers
                .AnyAsync(pm => pm.ProjectId == request.ProjectId
                             && pm.UserId == request.UserId);

            if (alreadyMember)
                return Conflict("User is already a member of this project.");

            var member = new ProjectMember
            {
                ProjectId = request.ProjectId,
                UserId = request.UserId,
                JoinedAt = DateTime.Now
            };

            _context.ProjectMembers.Add(member);
            await _context.SaveChangesAsync();

            return StatusCode(201, member);
        }

        // DELETE: api/ProjectMembers/1
        [Authorize(Roles = "Administrator,Project Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveProjectMember(int id)
        {
            var member = await _context.ProjectMembers.FindAsync(id);

            if (member == null)
                return NotFound("Project member not found.");

            _context.ProjectMembers.Remove(member);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class ProjectMemberRequest
    {
        public int ProjectId { get; set; }
        public int UserId { get; set; }
    }
}
