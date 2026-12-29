using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkSphere.API.Data;
using WorkSphere.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace WorkSphere.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            var projects = await _context.Projects.ToListAsync();

            return Ok(projects);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
            {
                return NotFound("Project not found.");
            }

            return Ok(project);
        }
        [HttpPost]
        [Authorize(Roles = "Administrator,Project Manager")]
        public async Task<IActionResult> CreateProject(Project newProject)
        {
            newProject.ProjectId = 0;
            newProject.CreatedAt = DateTime.Now;

            _context.Projects.Add(newProject);

            await _context.SaveChangesAsync();

            return StatusCode(201, newProject);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator,Project Manager")]
        public async Task<IActionResult> UpdateProject(int id, Project updatedProject)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
            {
                return NotFound("Project not found.");
            }

            project.ProjectName = updatedProject.ProjectName;
            project.Description = updatedProject.Description;
            project.Status = updatedProject.Status;
            project.StartDate = updatedProject.StartDate;
            project.EndDate = updatedProject.EndDate;

            await _context.SaveChangesAsync();

            return Ok(project);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator,Project Manager")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
            {
                return NotFound("Project not found.");
            }

            _context.Projects.Remove(project);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}