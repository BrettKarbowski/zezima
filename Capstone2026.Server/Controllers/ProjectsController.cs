using Capstone2026.Server.Data;
using Capstone2026.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Capstone2026.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public ProjectsController(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST: api/projects
        [HttpPost]
        public async Task<IActionResult> CreateProject(Project project)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            project.ProjectId = 0;

            _context.Projects.Add(project);

            await _context.SaveChangesAsync();

            var projectMember = new ProjectMember
            {
                ProjectId = project.ProjectId,
                UserId = user.Id,
                Role = "Owner"
            };

            _context.ProjectMembers.Add(projectMember);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetOneProject),
                new { projectId = project.ProjectId },
                project);
        }

        // GET: api/projects
        [HttpGet]
        public async Task<IActionResult> GetUsersProjects()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var projects = await _context.ProjectMembers
                .Where(pm => pm.UserId == user.Id)
                .Include(pm => pm.Project)
                .Select(pm => pm.Project)
                .ToListAsync();

            return Ok(projects);
        }

        // GET: api/projects/{projectId}
        [HttpGet("{projectId}")]
        public async Task<IActionResult> GetOneProject(int projectId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var projectMember = await _context.ProjectMembers
                .FirstOrDefaultAsync(pm =>
                pm.ProjectId == projectId && 
                pm.UserId == user.Id);

            if (projectMember == null)
            {
                return Forbid();
            }

            var project = await _context.Projects
                .Include(p => p.Members)
                .FirstOrDefaultAsync(p => p.ProjectId == projectId);

            if (project == null)
            {
                return NotFound();
            }

            return Ok(project);
        }

        [HttpPut("{projectId}")]
        public async Task<IActionResult> UpdateProject(int projectId, Project updatedProject)
        {
            return null;
        }

        [HttpDelete("{projectId}/archive")]
        public async Task<IActionResult> ArchiveProject(int projectId)
        {
            return null;
        }
    }
}
