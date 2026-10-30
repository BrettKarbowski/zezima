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
            project.CreatedAt = DateTime.UtcNow;
            project.IsArchived = false;

            _context.Projects.Add(project);

            await _context.SaveChangesAsync();

            var backlog = new Backlog
            {
                ProjectId = project.ProjectId
            };

            _context.Backlogs.Add(backlog);

            var defaultBoard = new Board
            {
                ProjectId = project.ProjectId,
                Name = $"{project.Name} Board",
                Status = "default",
                IsArchived = false
            };

            _context.Boards.Add(defaultBoard);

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
                new
                {
                    projectId = project.ProjectId,
                    name = project.Name,
                    description = project.Description,
                    createdAt = project.CreatedAt,
                    isArchived = project.IsArchived
                });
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
                .Select(pm => new
                {
                    projectId = pm.Project.ProjectId,
                    name = pm.Project.Name,
                    description = pm.Project.Description,
                    createdAt = pm.Project.CreatedAt,
                    isArchived = pm.Project.IsArchived
                })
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

            return Ok(new
            {
                projectId = project.ProjectId,
                name = project.Name,
                description = project.Description,
                createdAt = project.CreatedAt,
                isArchived = project.IsArchived,
                members = project.Members.Select(m => new
                {
                    userId = m.UserId,
                    role = m.Role
                })
            });
        }

        [HttpPut("{projectId}")]
        public async Task<IActionResult> UpdateProject(int projectId, Project updatedProject)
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
                .FirstOrDefaultAsync(p => p.ProjectId == projectId);

            if (project == null)
            {
                return NotFound();
            }

            project.Name = updatedProject.Name;
            project.Description = updatedProject.Description;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                projectId = project.ProjectId,
                name = project.Name,
                description = project.Description,
                createdAt = project.CreatedAt,
                isArchived = project.IsArchived
            });
        }

        [HttpDelete("{projectId}/archive")]
        public async Task<IActionResult> ArchiveProject(int projectId)
        {
            return StatusCode(501, "Project archiving has not been implemented yet.");
        }
    }
}
