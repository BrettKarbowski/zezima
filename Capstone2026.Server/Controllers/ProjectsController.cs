using Capstone2026.Server.Data;
using Capstone2026.Server.DTOs;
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
        /// <summary>
        /// Creates a project for the authenticated user, along with its backlog and default board.
        /// </summary>
        /// <param name="project">The project to create.</param>
        /// <returns>A 201 Created response with the project details, or a 401 Unauthorized response if the user is not
        /// authenticated.</returns>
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
                SprintGoal = "The default board for the project.",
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
        /// <summary>
        /// Retrieves the current user's non-archived projects.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> containing the project details, or an unauthorized response if the user
        /// cannot be retrieved.</returns>
        [HttpGet]
        public async Task<IActionResult> GetUsersProjects()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var projects = await _context.ProjectMembers
                .Where(pm => pm.UserId == user.Id && !pm.Project.IsArchived)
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
        /// <summary>
        /// Retrieves a project and its members.
        /// </summary>
        /// <param name="projectId">The ID of the project to retrieve.</param>
        /// <returns>An <see cref="IActionResult"/> containing the project details and members, or an unauthorized, forbidden, or
        /// not-found response.</returns>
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

        // PUT: api/projects/{projectId}
        /// <summary>
        /// Updates a project’s name and description.
        /// </summary>
        /// <param name="projectId">The identifier of the project to update.</param>
        /// <param name="updatedProject">The project containing the updated name and description.</param>
        /// <returns>An action result indicating whether the request was authorized and the project was found, or containing the
        /// updated project details.</returns>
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

        // DELETE: api/projects/{projectId}/archive
        /// <summary>
        /// Archives the specified project for the authenticated project member.
        /// </summary>
        /// <param name="projectId">The identifier of the project to archive.</param>
        /// <returns>A result indicating whether the request was unauthorized, forbidden, or the project was not found;
        /// otherwise, returns a no-content result.</returns>
        [HttpDelete("{projectId}/archive")]
        public async Task<IActionResult> ArchiveProject(int projectId)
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

            if (project.IsArchived)
            {
                return NoContent();
            }

            project.IsArchived = true;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/projects/{projectId}/restore
        /// <summary>
        /// Restores an archived project.
        /// </summary>
        /// <param name="projectId">The ID of the project to restore.</param>
        /// <returns>An action result containing the restored project's details, or an appropriate error response if the user is
        /// unauthorized, is not a project member, or the project is not found.</returns>
        [HttpPost("{projectId}/restore")]
        public async Task<IActionResult> RestoreProject(int projectId)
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

            project.IsArchived = false;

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

        // GET: api/projects/archived
        /// <summary>
        /// Retrieves the authenticated user's archived projects.
        /// </summary>
        /// <returns>An HTTP 401 response if the user is not found; otherwise, an HTTP 200 response containing the user's
        /// archived projects.</returns>
        [HttpGet("archived")]
        public async Task<IActionResult> GetUsersArchivedProjects()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var projects = await _context.ProjectMembers
                .Where(pm =>
                pm.UserId == user.Id && 
                pm.Project.IsArchived)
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

        [HttpPut("{projectId:int}/backlog/order")]
        public async Task<IActionResult> UpdateBacklogOrder(int projectId, [FromBody] BacklogOrderRequest request)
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

            if (request?.TaskIds == null)
            {
                return BadRequest("Task IDs are required.");
            }

            if (request.TaskIds.Distinct().Count() != request.TaskIds.Count)
            {
                return BadRequest("Task IDs must be unique.");
            }

            var backlogTasks = await _context.Tasks
                .Where(task => task.Backlog != null &&
                task.Backlog.ProjectId == projectId && 
                !task.IsArchived)
                .ToListAsync();

            var existingTaskIds = backlogTasks.Select(task => task.TaskId).ToHashSet();

            var submittedTaskIds = request.TaskIds.ToHashSet();

            if (!existingTaskIds.SetEquals(submittedTaskIds))
            {
                return BadRequest("The submitted task IDs must match the project's backlog tasks.");
            }

            var taskById = backlogTasks.ToDictionary(task => task.TaskId);

            for (var position = 0; position < request.TaskIds.Count; position++)
            {
                var taskId = request.TaskIds[position];
                taskById[taskId].BacklogOrder = position;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
