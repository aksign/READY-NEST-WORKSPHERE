using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using WorkSphere.API.Data;
using Microsoft.AspNetCore.Mvc;
using WorkSphere.API.Models;

namespace WorkSphere.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WorkTasksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WorkTasksController(ApplicationDbContext context)
        {
            _context = context;
        }
        //private static readonly List<WorkTask> tasks = new()
        //{
        //    new WorkTask
        //    {
        //        TaskId = 1,
        //        Title = "Create Login API",
        //        Description = "Develop user login endpoint",
        //        Status = "To Do",
        //        CreatedAt = DateTime.Now,
        //        DueDate = DateTime.Now.AddDays(3)
        //    },

        //    new WorkTask
        //    {
        //        TaskId = 2,
        //        Title = "Design Dashboard",
        //        Description = "Create employee dashboard UI",
        //        Status = "In Progress",
        //        CreatedAt = DateTime.Now,
        //        DueDate = DateTime.Now.AddDays(5)
        //    }
        //};

        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var tasks = await _context.WorkTasks
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Ok(tasks);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var task = await _context.WorkTasks.FindAsync(id);

            if (task == null)
            {
                return NotFound("Task not found.");
            }

            return Ok(task);
        }
        //public IActionResult GetTasks()
        //{
        //    return Ok(tasks);
        //}
        [Authorize(Roles = "Administrator,Project Manager")]
        [HttpPost]
        public async Task<IActionResult> CreateTask(WorkTask newTask)
        {
            newTask.TaskId = 0;
            newTask.CreatedAt = DateTime.Now;

            _context.WorkTasks.Add(newTask);

            await _context.SaveChangesAsync();

            return StatusCode(201, newTask);
        }
        //[HttpPost]
        //public IActionResult CreateTask(WorkTask newTask)
        //{
        //    newTask.TaskId = tasks.Count + 1;
        //    newTask.CreatedAt = DateTime.Now;

        //    tasks.Add(newTask);

        //    return StatusCode(201, newTask);
        //}
        [Authorize(Roles = "Administrator,Project Manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, WorkTask updatedTask)
        {
            var task = await _context.WorkTasks.FindAsync(id);

            if (task == null)
            {
                return NotFound("Task not found.");
            }

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.Status = updatedTask.Status;
            task.DueDate = updatedTask.DueDate;

            await _context.SaveChangesAsync();

            return Ok(task);
        }
        //[HttpPut("{id}")]
        //public IActionResult UpdateTask(int id, WorkTask updatedTask)
        //{
        //    var task = tasks.FirstOrDefault(t => t.TaskId == id);

        //    if (task == null)
        //    {
        //        return NotFound("Task not found.");
        //    }

        //    task.Title = updatedTask.Title;
        //    task.Description = updatedTask.Description;
        //    task.Status = updatedTask.Status;
        //    task.DueDate = updatedTask.DueDate;

        //    return Ok(task);
        //}
        [Authorize(Roles = "Administrator,Project Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.WorkTasks.FindAsync(id);

            if (task == null)
            {
                return NotFound("Task not found.");
            }

            _context.WorkTasks.Remove(task);

            await _context.SaveChangesAsync();

            return NoContent();
        }
        //[HttpDelete("{id}")]
        //public IActionResult DeleteTask(int id)
        //{
        //    var task = tasks.FirstOrDefault(t => t.TaskId == id);

        //    if (task == null)
        //    {
        //        return NotFound("Task not found.");
        //    }

        //    tasks.Remove(task);

        //    return NoContent();
        //}
    }
}
