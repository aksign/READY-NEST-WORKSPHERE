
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
    public class TaskCommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TaskCommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/TaskComments
        [HttpGet]
        public async Task<IActionResult> GetComments()
        {
            var comments = await _context.TaskComments
                .Include(c => c.WorkTask)
                .Include(c => c.User)
                .Select(c => new
                {
                    c.CommentId,
                    c.TaskId,
                    TaskTitle = c.WorkTask!.Title,
                    c.UserId,
                    UserName = c.User!.FullName,
                    c.CommentText,
                    c.CreatedAt
                })
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(comments);
        }

        // GET: api/TaskComments/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetComment(int id)
        {
            var comment = await _context.TaskComments
                .Include(c => c.WorkTask)
                .Include(c => c.User)
                .Where(c => c.CommentId == id)
                .Select(c => new
                {
                    c.CommentId,
                    c.TaskId,
                    TaskTitle = c.WorkTask!.Title,
                    c.UserId,
                    UserName = c.User!.FullName,
                    c.CommentText,
                    c.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (comment == null)
                return NotFound("Comment not found.");

            return Ok(comment);
        }

        // GET: api/TaskComments/Task/1
        [HttpGet("Task/{taskId}")]
        public async Task<IActionResult> GetTaskComments(int taskId)
        {
            var taskExists = await _context.WorkTasks
                .AnyAsync(t => t.TaskId == taskId);

            if (!taskExists)
                return NotFound("Task not found.");

            var comments = await _context.TaskComments
                .Where(c => c.TaskId == taskId)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new
                {
                    c.CommentId,
                    c.TaskId,
                    c.UserId,
                    UserName = c.User!.FullName,
                    c.CommentText,
                    c.CreatedAt
                })
                .ToListAsync();

            return Ok(comments);
        }

        // POST: api/TaskComments
        [Authorize(Roles = "Administrator,Project Manager")]
        [HttpPost]
        public async Task<IActionResult> AddComment(
            TaskCommentRequest request)
        {
            var taskExists = await _context.WorkTasks
                .AnyAsync(t => t.TaskId == request.TaskId);

            if (!taskExists)
                return NotFound("Task not found.");

            var userExists = await _context.Users
                .AnyAsync(u => u.UserId == request.UserId);

            if (!userExists)
                return NotFound("User not found.");

            var comment = new TaskComment
            {
                TaskId = request.TaskId,
                UserId = request.UserId,
                CommentText = request.CommentText,
                CreatedAt = DateTime.Now
            };

            _context.TaskComments.Add(comment);
            await _context.SaveChangesAsync();

            return StatusCode(201, comment);
        }

        // DELETE: api/TaskComments/1
        [Authorize(Roles = "Administrator,Project Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.TaskComments.FindAsync(id);

            if (comment == null)
                return NotFound("Comment not found.");

            _context.TaskComments.Remove(comment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class TaskCommentRequest
    {
        public int TaskId { get; set; }

        public int UserId { get; set; }

        public string CommentText { get; set; } = string.Empty;
    }
}
