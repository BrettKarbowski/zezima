using Capstone2026.Server.Data;
using Capstone2026.Server.DTOs;
using Capstone2026.Server.Models;
using Capstone2026.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Microsoft.AspNetCore.RateLimiting;

namespace Capstone2026.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly SprintSnapshotService _snapshotService;

        public TasksController(AppDbContext context, UserManager<User> userManager, SprintSnapshotService snapshotService)
        {
            _context = context;
            _userManager = userManager;
            _snapshotService = snapshotService;
        }

        private async Task<bool> IsProjectMemberAsync(int projectId, int userId)
        {
            return await _context.ProjectMembers
                .AnyAsync(pm => pm.ProjectId == projectId && 
                pm.UserId == userId);
        }

        private async Task<bool> CanAccessTaskAsync(Models.Task task, int userId) 
        {
            var projectId = await _context.Backlogs
                .Where(b => b.BacklogId == task.BacklogId)
                .Select(b => (int?)b.ProjectId)
                .FirstOrDefaultAsync();

            if (!projectId.HasValue)
            {
                return false;
            }

            return await IsProjectMemberAsync(projectId.Value, userId);
        }

        // Note: For now, since project creation hasn't been setup, pretend that all taskIDs are globally unique.
        // GET: /api/tasks/:taskId
        [HttpGet("{taskId:int}")]
        public async Task<IActionResult> GetTask(int taskId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
            {
                return NotFound();
            }

            var authorized = await CanAccessTaskAsync(task, user.Id);

            if (!authorized)
            {
                return Forbid();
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
                attachments = ReadAttachmentMetadata(task)
                    .Select(a => ToAttachmentResponse(task.TaskId, a))
                    .ToList(),
                comments = task.Comments,
                createdAt = task.CreatedAt,
                lastUpdatedAt = task.LastUpdatedAt,
                isArchived = task.IsArchived,
            });
        }

        // POST: /api/tasks
        [HttpPost("/api/projects/{projectId}/tasks")]
        public async Task<IActionResult> CreateTask(int projectId, Models.Task task)
        {
            // Get currently authenticated user
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var projectMember = await _context.ProjectMembers
                .AnyAsync(pm =>
                    pm.ProjectId == projectId &&
                    pm.UserId == user.Id);

            if (!projectMember)
            {
                return Forbid();
            }

            // Find the existing project and its backlog.
            var project = await _context.Projects
                .Include(project => project.Backlog)
                .FirstOrDefaultAsync(project => project.ProjectId == projectId);

            if (project == null)
            {
                return BadRequest("No project exists.");
            }

            if (project.Backlog == null)
            {
                return BadRequest("The project does not have a backlog.");
            }

            var nextBacklogOrder = await _context.Tasks
                .Where(t => t.BacklogId == project.Backlog.BacklogId)
                .Select(t => (int?)t.BacklogOrder)
                .MaxAsync() ?? -1;

            task.BacklogOrder = nextBacklogOrder + 1;

            // Automatically attach the task to the project's backlog.
            task.BacklogId = project.Backlog.BacklogId;
            
            // Find the default board and attach the task to it
            var defaultBoard = await _context.Boards.FirstOrDefaultAsync(b =>
                b.ProjectId == projectId &&
                b.Status == "default" &&
                !b.IsArchived);

            if (defaultBoard == null)
            {
                return BadRequest("The project does not have a default board.");
            }

            task.BoardId = defaultBoard.BoardId;

            // Assign authenticated user as creator
            task.CreatedById = user.Id;

            // These values are controlled by the server.
            task.CreatedAt = DateTime.UtcNow;
            task.LastUpdatedAt = DateTime.UtcNow;
            task.IsArchived = false;
            task.BoardId = defaultBoard.BoardId;

            // Set defaults for the status and task types
            task.TaskDetails = JsonDocument.Parse("""
                {
                    "status": "toDo",
                    "taskType": "task"
                }
             """);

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
                .FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
            {
                return NotFound(new { message = "Task not found." });
            }

            // Verify project membership through the task's backlog.
            var projectId = await _context.Backlogs
                .Where(b => b.BacklogId == task.BacklogId)
                .Select(b => (int?)b.ProjectId)
                .FirstOrDefaultAsync();

            if (projectId == null)
            {
                return NotFound(new { message = "Task's project was not found." });
            }
                
            var isMember = await _context.ProjectMembers.AnyAsync(pm =>
                pm.ProjectId == projectId.Value &&
                pm.UserId == user.Id);

            if (!isMember)
            {
                return Forbid();
            }

            var originalBoardId = task.BoardId;
            var previousStatus = GetTaskStatus(task);

            if (request.Title != null)
            { 
                task.Title = request.Title.Trim();
            }

            if (request.Description != null)
            {
                task.Description = request.Description;
            }

            if (request.TaskDetails.HasValue)
            {
                task.TaskDetails = JsonDocument.Parse(request.TaskDetails.Value.GetRawText());
            }

            var updatedStatus = GetTaskStatus(task);

            // Compare updated status against previous status
            var statusChanged = !string.Equals(
                previousStatus,
                updatedStatus,
                StringComparison.OrdinalIgnoreCase
            );

            var now = DateTime.UtcNow;

            var revision = new
            {
                modifiedById = user.Id,
                modifiedAt = now,
                action = "updated",
                fields = new[]
                {
                    "title",
                    "description",
                    "boardId",
                    "taskDetails"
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
            task.LastUpdatedAt = now;

            await using var transaction = await _context.Database.BeginTransactionAsync();

            await _context.SaveChangesAsync();

            // Record a snapshot only when a task's status changes while it belongs to an active sprint.
            if (statusChanged && !task.IsArchived && originalBoardId.HasValue)
            {
                await _snapshotService.RecordSnapshotAsync(projectId.Value, originalBoardId.Value);
            }

            await transaction.CommitAsync();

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
                attachments = ReadAttachmentMetadata(task)
                    .Select(a => ToAttachmentResponse(task.TaskId, a))
                    .ToList(),
                createdAt = task.CreatedAt,
                lastUpdatedAt = task.LastUpdatedAt,
                isArchived = task.IsArchived,
            });
        }

        // PUT: /api/tasks/:taskId/board
        [HttpPatch("{taskId:int}/board")]
        public async Task<IActionResult> ChangeTaskBoard(int taskId, [FromBody] int? boardId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
                return NotFound();

            var projectId = await _context.Backlogs
                .Where(b => b.BacklogId == task.BacklogId)
                .Select(b => (int?)b.ProjectId)
                .FirstOrDefaultAsync();

            if (projectId == null)
                return NotFound(new { message = "Task project not found." });

            var isMember = await _context.ProjectMembers.AnyAsync(pm =>
                pm.ProjectId == projectId.Value && pm.UserId == user.Id);

            if (!isMember)
                return Forbid();

            if (boardId.HasValue)
            {
                var targetBoard = await _context.Boards.FirstOrDefaultAsync(b =>
                    b.BoardId == boardId.Value &&
                    b.ProjectId == projectId.Value &&
                    !b.IsArchived);

                if (targetBoard == null)
                {
                    return BadRequest(new
                    {
                        message = "Invalid board for this project."
                    });
                }

                if (targetBoard.Status != "active" && targetBoard.Status != "default")
                {
                    return BadRequest(new
                    {
                        message = "Tasks can only be moved to an active sprint or the project's default board."
                    });
                }
            }

            var previousBoardId = task.BoardId;

            // Nothing changed, so there is no reason to create a snapshot.
            if (previousBoardId == boardId)
            {
                return NoContent();
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            task.BoardId = boardId;
            task.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Update the sprint the task was removed from.
            if (previousBoardId.HasValue)
            {
                await _snapshotService.RecordSnapshotAsync(projectId.Value, previousBoardId.Value);
            }

            // Update the sprint the task was added to.
            if (boardId.HasValue)
            {
                await _snapshotService.RecordSnapshotAsync(projectId.Value, boardId.Value);
            }

            await transaction.CommitAsync();

            return NoContent();
        }

        // DELETE: /api/tasks/:taskId
        [HttpDelete("{taskId:int}")]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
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

            var authorized = await CanAccessTaskAsync(task, user.Id);

            if (!authorized)
            {
                return Forbid();
            }

            var projectId = await _context.Backlogs
                .Where(b => b.BacklogId == task.BacklogId)
                .Select(b => (int?)b.ProjectId)
                .FirstOrDefaultAsync();

            if (projectId == null)
            {
                return NotFound(new
                {
                    message = "Task's project was not found."
                });
            }

            var isMember = await _context.ProjectMembers.AnyAsync(pm =>
                pm.ProjectId == projectId.Value &&
                pm.UserId == user.Id);

            if (!isMember)
            {
                return Forbid();
            }

            var originalBoardId = task.BoardId;

            await using var transaction = await _context.Database.BeginTransactionAsync();

            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync();

            // Update sprint scope after deleting the task.
            if (originalBoardId.HasValue)
            {
                await _snapshotService.RecordSnapshotAsync(projectId.Value, originalBoardId.Value);
            }

            await transaction.CommitAsync();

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

            var authorized = await CanAccessTaskAsync(task, user.Id);

            if (!authorized)
            {
                return Forbid();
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

        // GET: /api/projects/{projectId}/tasks
        [HttpGet("/api/projects/{projectId}/tasks")]
        public async Task<IActionResult> GetProjectTasks(int projectId, [FromQuery] int? boardId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var projectMember = await _context.ProjectMembers
                .AnyAsync(pm =>
                    pm.ProjectId == projectId &&
                    pm.UserId == user.Id);

            if (!projectMember)
            {
                return Forbid();
            }

            var project = await _context.Projects
                .Include(p => p.Backlog)
                .FirstOrDefaultAsync(p => p.ProjectId == projectId);

            if (project == null)
            {
                return NotFound("Project not found.");
            }

            if (project.Backlog == null)
            {
                return BadRequest("Project does not have a backlog.");
            }
            
            // Query for a board on the project
            var query = _context.Tasks.Where(t => t.BacklogId == project.Backlog.BacklogId && !t.IsArchived);

            if (boardId.HasValue)
            {
                var boardExists = await _context.Boards
                    .AnyAsync(b =>
                        b.BoardId == boardId.Value &&
                        b.ProjectId == projectId);

                if (!boardExists)
                {
                    return NotFound(new
                    {
                        message = "Board not found in this project."
                    });
                }

                query = query.Where(t => t.BoardId == boardId.Value);
            }

            var tasks = await query
                .OrderBy(t => t.BacklogOrder)
                .ThenBy(t => t.TaskId)
                .ToListAsync();

            var result = tasks.Select(t => new
            {
                taskId = t.TaskId,
                backlogId = t.BacklogId,
                boardId = t.BoardId,
                createdById = t.CreatedById,
                title = t.Title,
                description = t.Description,
                taskDetails = t.TaskDetails,
                backlogOrder = t.BacklogOrder,
                revisionHistory = t.RevisionHistory,
                attachments = ReadAttachmentMetadata(t)
                        .Select(a => ToAttachmentResponse(t.TaskId, a))
                        .ToList(),
                comments = t.Comments,
                createdAt = t.CreatedAt,
                lastUpdatedAt = t.LastUpdatedAt,
                isArchived = t.IsArchived
            });

            return Ok(result);
        }

        // GET: /api/projects/{projectId}/tasks/archived
        [HttpGet("/api/projects/{projectId}/tasks/archived")]
        public async Task<IActionResult> GetProjectArchivedTasks(int projectId, [FromQuery] int? boardId)
        {
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Unauthorized();
            }

            var projectMember = await _context.ProjectMembers
                .AnyAsync(pm => 
                    pm.ProjectId == projectId && 
                    pm.UserId == user.Id);

            if (!projectMember)
            {
                return Forbid();
            }

            var project = await _context.Projects
                .Include(p => p.Backlog)
                .FirstOrDefaultAsync(p => p.ProjectId == projectId);

            if (project == null)
            {
                return NotFound("Project not found.");
            }

            if (project.Backlog == null)
            {
                return BadRequest("Project does not have a backlog.");
            }

            var query = _context.Tasks.Where(t => t.BacklogId == project.Backlog.BacklogId && t.IsArchived);

            if (boardId.HasValue)
            {
                var boardExists = await _context.Boards
                    .AnyAsync(b => 
                        b.BoardId == boardId.Value && 
                        b.ProjectId == projectId);

                if (!boardExists)
                {
                    return NotFound(new
                    {
                        message = "Board not found in this project."
                    });
                }

                query = query.Where(t => t.BoardId == boardId.Value);
            }

            var tasks = await query
                .OrderBy(t => t.BacklogOrder)
                .ThenBy(t => t.TaskId)
                .ToListAsync();

            var result = tasks.Select(t => new
            {
                taskId = t.TaskId,
                backlogId = t.BacklogId,
                boardId = t.BoardId,
                createdById = t.CreatedById,
                title = t.Title,
                description = t.Description,
                taskDetails = t.TaskDetails,
                backlogOrder = t.BacklogOrder,
                revisionHistory = t.RevisionHistory,
                attachments = ReadAttachmentMetadata(t).Select(a => ToAttachmentResponse(t.TaskId, a)).ToList(),
                comments = t.Comments,
                createdAt = t.CreatedAt,
                lastUpdatedAt = t.LastUpdatedAt,
                isArchived = t.IsArchived
            });

            return Ok(result);
        }

        // POST: /api/tasks/{taskId}/attachments
        [EnableRateLimiting("FileUpload")]
        [HttpPost("{taskId:int}/attachments")]
        [RequestSizeLimit(26 * 1024 * 1024)] // 26 MB size limit
        public async Task<IActionResult> UploadAttachment(int taskId, IFormFile file, [FromServices] IFileStorage storage, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "A file is required." });
            }

            const long maxFileSize = 25 * 1024 * 1024;

            if (file.Length > maxFileSize)
            {
                return BadRequest(new
                {
                    message = "The maximum file size is 25 MB."
                });
            }

            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
            {
                return NotFound(new { message = "Task not found." });
            }

            var authorized = await CanAccessTaskAsync(task, user.Id);

            if (!authorized)
            {
                return Forbid();
            }

            var attachments = ReadAttachmentMetadata(task);

            // Generate the storage key on the server
            var extension = Path.GetExtension(Path.GetFileName(file.FileName));

            if (extension.Length > 20 || extension.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '.'))
            {
                extension = string.Empty;
            }

            var attachment = new AttachmentMetadata
            {
                Id = Guid.NewGuid(),
                FileName = Path.GetFileName(file.FileName),
                ContentType = string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType,
                Size = file.Length,
                StorageKey = $"tasks/{taskId}/{Guid.NewGuid():N}{extension}",
                UploadedById = user.Id,
                UploadedAt = DateTime.UtcNow
            };

            // Store the binary file first.
            await using (var input = file.OpenReadStream())
            {
                await storage.SaveAsync(
                    input,
                    attachment.StorageKey,
                    cancellationToken);
            }

            try
            {
                attachments.Add(attachment);

                task.Attachments = JsonDocument.Parse(JsonSerializer.Serialize(attachments, AttachmentJsonOptions));

                task.LastUpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                // Avoid leaving an orphaned file if the database update fails.
                await storage.DeleteAsync(
                    attachment.StorageKey,
                    cancellationToken);

                throw;
            }

            return Created($"/api/tasks/{taskId}/attachments/{attachment.Id}", ToAttachmentResponse(taskId, attachment));
        }


        // GET: /api/tasks/{taskId}/attachments/{attachmentId}
        [HttpGet("{taskId:int}/attachments/{attachmentId:guid}")]
        public async Task<IActionResult> DownloadAttachment(int taskId, Guid attachmentId, [FromServices] IFileStorage storage, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
            {
                return NotFound(new { message = "Task not found." });
            }

            var authorized = await CanAccessTaskAsync(task, user.Id);

            if (!authorized)
            {
                return Forbid();
            }

            var attachment = ReadAttachmentMetadata(task).FirstOrDefault(a => a.Id == attachmentId);

            if (attachment == null)
            {
                return NotFound(new { message = "Attachment not found." });
            }

            try
            {
                var stream = await storage.OpenAsync(
                    attachment.StorageKey,
                    cancellationToken);

                return File(
                    stream,
                    attachment.ContentType,
                    attachment.FileName,
                    enableRangeProcessing: true);
            }
            catch (FileNotFoundException)
            {
                return NotFound(new
                {
                    message = "The attachment file could not be found in storage."
                });
            }
        }


        // DELETE: /api/tasks/{taskId}/attachments/{attachmentId}
        [HttpDelete("{taskId:int}/attachments/{attachmentId:guid}")]
        public async Task<IActionResult> DeleteAttachment(int taskId, Guid attachmentId, [FromServices] IFileStorage storage, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
            {
                return NotFound(new { message = "Task not found." });
            }

            var authorized = await CanAccessTaskAsync(task, user.Id);

            if (!authorized)
            {
                return Forbid();
            }

            var attachments = ReadAttachmentMetadata(task);

            var attachment = attachments.FirstOrDefault(a => a.Id == attachmentId);

            if (attachment == null)
            {
                return NotFound(new { message = "Attachment not found." });
            }

            attachments.Remove(attachment);

            task.Attachments = JsonDocument.Parse(JsonSerializer.Serialize(attachments, AttachmentJsonOptions));

            task.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            // The database no longer references this file
            // If deletion fails, an orphaned file may need cleanup
            await storage.DeleteAsync(attachment.StorageKey, cancellationToken);

            // Return the remaining metadata in the shape expected by Vue
            return Ok(attachments.Select(a => ToAttachmentResponse(taskId, a)));
        }


        // Reads the JSONB attachment array
        private static List<AttachmentMetadata> ReadAttachmentMetadata(Models.Task task)
        {
            if (task.Attachments == null ||
                task.Attachments.RootElement.ValueKind != JsonValueKind.Array)
            {
                return new List<AttachmentMetadata>();
            }

            return JsonSerializer.Deserialize<List<AttachmentMetadata>>(
                task.Attachments.RootElement.GetRawText(),
                AttachmentJsonOptions)
                ?? new List<AttachmentMetadata>();
        }


        // Map the database model to the existing frontend interface
        private static object ToAttachmentResponse(int taskId, AttachmentMetadata attachment)
        {
            return new
            {
                attachmentId = attachment.Id.ToString(),
                fileName = attachment.FileName,
                fileUrl = $"/api/tasks/{taskId}/attachments/{attachment.Id}",
                contentType = attachment.ContentType,
                fileSize = attachment.Size,
                uploadedById = attachment.UploadedById,
                uploadedAt = attachment.UploadedAt
            };
        }

        private static readonly JsonSerializerOptions AttachmentJsonOptions = new(JsonSerializerDefaults.Web)
        {
            PropertyNameCaseInsensitive = true
        };

        // Determines the task's status based on its TaskDetails JSON schema
        private static string GetTaskStatus(Models.Task task)
        {
            if (task.TaskDetails == null)
            {
                return "todo";
            }

            var root = task.TaskDetails.RootElement;

            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("status", out var statusElement) ||
                statusElement.ValueKind != JsonValueKind.String)
            {
                return "todo";
            }

            return (statusElement.GetString() ?? "todo")
                .ToLowerInvariant()
                .Replace(" ", "")
                .Replace("_", "")
                .Replace("-", "");
        }
    }
}
