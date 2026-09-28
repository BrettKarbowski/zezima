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
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public TasksController(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /api/tasks
        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            // Logic to retrieve all tasks from the database or any data source
            var tasks = await _context.Tasks
                .Include(task => task.Assignments)
                    .ThenInclude(assignment => assignment.User)
                .OrderBy(task => task.TaskId)
                .ToListAsync();

            return Ok(tasks);
        }

        // Note: For now, since project creation hasn't been setup, pretend that all taskIDs are globally unique.
        // GET: /api/tasks/:taskId
        [HttpGet("{taskId}")]
        public async Task<IActionResult> GetTask(int taskId)
        {
            var task = await _context.Tasks
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.User)
                .FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                taskId = task.TaskId,
                backlogId = task.BacklogId,
                boardId = task.BoardId,
                createdById = task.CreatedById,
                title = task.Title,
                description = task.Description,
                taskDetails = task.TaskDetails,
                revisionHistory = task.RevisionHistory,
                attachments = task.Attachments,
                comments = task.Comments,
                createdAt = task.CreatedAt,
                lastUpdatedAt = task.LastUpdatedAt,
                isArchived = task.IsArchived
            });
        }

        // POST: /api/tasks
        [HttpPost]
        public async Task<IActionResult> CreateTask(Models.Task task)
        {
            // Get currently authenticated user
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            // Find the existing project and its backlog.
            var project = await _context.Projects
                .Include(project => project.Backlog)
                .FirstOrDefaultAsync();

            if (project == null)
            {
                return BadRequest("No project exists.");
            }

            if (project.Backlog == null)
            {
                return BadRequest("The project does not have a backlog.");
            }

            // Automatically attach the task to the project's backlog.
            task.BacklogId = project.Backlog.BacklogId;

            // Assign authenticated user as creator
            task.CreatedById = user.Id;

            // These values are controlled by the server.
            task.CreatedAt = DateTime.UtcNow;
            task.LastUpdatedAt = DateTime.UtcNow;
            task.IsArchived = false;

            _context.Tasks.Add(task);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                taskId = task.TaskId,
                backlogId = task.BacklogId,
                boardId = task.BoardId,
                createdById = task.CreatedById,
                title = task.Title,
                description = task.Description,
                taskDetails = task.TaskDetails,
                revisionHistory = task.RevisionHistory,
                attachments = task.Attachments,
                comments = task.Comments,
                createdAt = task.CreatedAt,
                lastUpdatedAt = task.LastUpdatedAt,
                isArchived = task.IsArchived,
            });
        }
    }
}
