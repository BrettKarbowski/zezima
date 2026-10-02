using Capstone2026.Server.Data;
using Capstone2026.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Capstone2026.Server.DTOs;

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
                isArchived = task.IsArchived,
                assignments = task.Assignments.Select(a => new
                {
                    taskId = a.TaskId,
                    userId = a.UserId,
                    assignedAt = a.AssignedAt,
                    user = new
                    {
                        userId = a.User.Id,
                        username = a.User.UserName ?? string.Empty
                    }
                })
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

        // PUT: /api/tasks/:taskId
        [HttpPut("{taskId:int}")]
        public async Task<IActionResult> UpdateTask(int taskId, UpdateTaskRequest request)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var task = await _context.Tasks
                .Include(t => t.Assignments)
                .FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
            {
                return NotFound(new
                {
                    message = "Task not found."
                });
            }

            // Basic task information
            task.Title = request.Title.Trim();
            task.Description = request.Description;

            // Board
            task.BoardId = request.BoardId ?? task.BoardId;

            // TaskDetails
            if (request.TaskDetails.HasValue)
            {
                task.TaskDetails = JsonDocument.Parse(
                    request.TaskDetails.Value.GetRawText());
            }

            // Assignees
            if (request.AssigneeIds != null)
            {
                _context.TaskAssignments.RemoveRange(
                    task.Assignments
                );

                var distinctUserIds =
                    request.AssigneeIds.Distinct().ToList();

                foreach (var userId in distinctUserIds)
                {
                    var exists = await _context.Users
                        .AnyAsync(u => u.Id == userId);

                    if (!exists)
                    {
                        continue;
                    }

                    task.Assignments.Add(new TaskAssignment
                    {
                        TaskId = task.TaskId,
                        UserId = userId,
                        AssignedAt = DateTime.UtcNow
                    });
                }
            }

            // Revision history
            var revision = new
            {
                modifiedById = user.Id,
                modifiedAt = DateTime.UtcNow,
                action = "updated",
                fields = new[]
                {
                    "title",
                    "description",
                    "boardId",
                    "taskDetails",
                    "assignments"
                }
            };

            var revisions = new List<JsonElement>();

            if (task.RevisionHistory != null &&
                task.RevisionHistory.RootElement.ValueKind == JsonValueKind.Array)
            {
                revisions = task.RevisionHistory
                    .RootElement
                    .EnumerateArray()
                    .Select(element => element.Clone())
                    .ToList();
            }

            revisions.Add(
                JsonSerializer.SerializeToElement(revision)
            );

            task.RevisionHistory = JsonDocument.Parse(
                JsonSerializer.Serialize(revisions)
            );

            // Timestamp
            task.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Reload assignments
            await _context.Entry(task)
                .Collection(t => t.Assignments)
                .Query()
                .Include(a => a.User)
                .LoadAsync();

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
                createdAt = task.CreatedAt,
                lastUpdatedAt = task.LastUpdatedAt,
                isArchived = task.IsArchived,
                assignments = task.Assignments.Select(a => new
                {
                    taskId = a.TaskId,
                    userId = a.UserId,
                    assignedAt = a.AssignedAt,

                    user = new
                    {
                        userId = a.User.Id,
                        username = a.User.UserName ?? string.Empty
                    }
                })
            });
        }

        // DELETE: /api/tasks/:taskId
        [HttpDelete("{taskId:int}")]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            var task = await _context.Tasks
                .Include(t => t.Assignments)
                .FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
            {
                return NotFound(new
                {
                    message = "Task not found."
                });
            }

            _context.TaskAssignments.RemoveRange(task.Assignments);
            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: /api/tasks/:taskId/comments
        [HttpPost("{taskId:int}/comments")]
        public async Task<IActionResult> AddComment(int taskId, AddTaskCommentRequest request)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var content = request.Content?.Trim();

            if (string.IsNullOrWhiteSpace(content))
            {
                return BadRequest(new
                {
                    message = "Comment cannot be empty."
                });
            }

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
            {
                return NotFound(new
                {
                    message = "Task not found."
                });
            }

            var comments = new List<JsonElement>();

            if (task.Comments != null &&
                task.Comments.RootElement.ValueKind == JsonValueKind.Array)
            {
                comments = task.Comments
                    .RootElement
                    .EnumerateArray()
                    .Select(comment => comment.Clone())
                    .ToList();
            }

            var comment = new
            {
                commentId = Guid.NewGuid().ToString(),
                userId = user.Id,
                username = user.UserName ?? string.Empty,
                content,
                parentCommentId = request.ParentCommentId,
                createdAt = DateTime.UtcNow,
                updatedAt = (DateTime?)null
            };

            comments.Add(
                JsonSerializer.SerializeToElement(comment)
            );

            task.Comments = JsonDocument.Parse(
                JsonSerializer.Serialize(comments)
            );

            task.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                commentId = comment.commentId,
                userId = comment.userId,
                username = comment.username,
                content = comment.content,
                parentCommentId = comment.parentCommentId,
                createdAt = comment.createdAt,
                updatedAt = comment.updatedAt
            });
        }
    }
}
