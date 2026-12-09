using Capstone2026.Server.Data;
using Capstone2026.Server.DTOs;
using Capstone2026.Server.Models;
using Capstone2026.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Capstone2026.Server.Controllers
{
    [ApiController]
    [Route("api/projects/{projectId:int}/boards")]
    [Authorize]
    public class BoardsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly SprintSnapshotService _snapshotService;

        public BoardsController(
            AppDbContext context,
            UserManager<User> userManager,
            SprintSnapshotService snapshotService)
        {
            _context = context;
            _userManager = userManager;
            _snapshotService = snapshotService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBoards(int projectId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var isMember = await _context.ProjectMembers
                .AnyAsync(pm => pm.ProjectId == projectId && 
                pm.UserId == user.Id);

            if (!isMember)
            {
                return Forbid();
            }

            var boards = await _context.Boards
                .AsNoTracking()
                .Where(b => b.ProjectId == projectId && !b.IsArchived)
                .OrderByDescending(b => b.StartDate)
                .Select(b => new
                {
                    boardId = b.BoardId,
                    name = b.Name,
                    startDate = b.StartDate,
                    endDate = b.EndDate,
                    status = b.Status,
                    sprintGoal = b.SprintGoal,

                    // Sprint reporting metrics
                    plannedTaskCount = b.PlannedTaskCount,
                    completedTaskCount = b.CompletedTaskCount,
                    toDoTaskCount = b.ToDoTaskCount,
                    inProgressTaskCount = b.InProgressTaskCount,
                    inReviewTaskCount = b.InReviewTaskCount,
                    addedTaskCount = b.AddedTaskCount,
                    removedTaskCount = b.RemovedTaskCount,
                    completionRate = b.CompletionRate,
                    reportGeneratedAt = b.ReportGeneratedAt,

                    isArchived = b.IsArchived
                })
                .ToListAsync();

            return Ok(boards);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBoard(int projectId, [FromBody] CreateBoardRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest(new
                {
                    message = "A board name is required."
                });
            }

            if (request.StartDate.HasValue && request.EndDate.HasValue && request.EndDate.Value.Date < request.StartDate.Value.Date)
            {
                return BadRequest(new
                {
                    message = "The end date must be on or after the start date."
                });
            }

            if (request.Goal?.Length > 2000)
            {
                return BadRequest(new
                {
                    message = "The sprint goal must not exceed 2000 characters."
                });
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var isProjectMember = await _context.ProjectMembers
                .AnyAsync(member =>
                    member.ProjectId == projectId &&
                    member.UserId == user.Id);

            if (!isProjectMember)
            {
                return Forbid();
            }

            var projectExists = await _context.Projects
                .AnyAsync(p => p.ProjectId == projectId);

            if (!projectExists)
            {
                return NotFound();
            }

            // Check if an already active sprint exists for the project
            var hasActiveBoard = await _context.Boards
                .AnyAsync(b =>
                    b.ProjectId == projectId &&
                    b.Status == "active" &&
                    !b.IsArchived);

            if (hasActiveBoard)
            {
                return Conflict(new
                {
                    message = "This project already has an active sprint. Complete or archive it before starting another."
                });
            }

            var board = new Board
            {
                ProjectId = projectId,
                Name = request.Name.Trim(),
                StartDate = request.StartDate?.Date,
                EndDate = request.EndDate?.Date,
                SprintGoal = string.IsNullOrWhiteSpace(request.Goal)
                    ? null
                    : request.Goal.Trim(),
                Status = "active",
                IsArchived = false
            };

            _context.Boards.Add(board);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                boardId = board.BoardId,
                projectId = board.ProjectId,
                name = board.Name,
                startDate = board.StartDate,
                endDate = board.EndDate,
                goal = board.SprintGoal,
                status = board.Status,
                isArchived = board.IsArchived
            });
        }

        [HttpPost("{boardId:int}/end")]
        public async Task<IActionResult> EndSprint(int projectId, int boardId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var isProjectMember = await _context.ProjectMembers.AnyAsync(
                member => member.ProjectId == projectId &&
                          member.UserId == user.Id);

            if (!isProjectMember)
                return Forbid();

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var sprint = await _context.Boards.FirstOrDefaultAsync(
                board => board.BoardId == boardId &&
                         board.ProjectId == projectId &&
                         !board.IsArchived);

            if (sprint == null)
            {
                return NotFound(new
                {
                    message = "The sprint was not found."
                });
            }

            if (!string.Equals(
                    sprint.Status, "active",
                    StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new
                {
                    message = "Only an active sprint can be ended."
                });
            }

            var defaultBoard = await _context.Boards.FirstOrDefaultAsync(
                board => board.ProjectId == projectId &&
                         board.Status == "default" &&
                         !board.IsArchived);

            if (defaultBoard == null)
            {
                return Conflict(new
                {
                    message = "The project's default board could not be found."
                });
            }

            var sprintTasks = await _context.Tasks
                .Where(task => 
                task.BoardId == boardId && 
                !task.IsArchived && 
                _context.Backlogs.Any(backlog => 
                    backlog.BacklogId == task.BacklogId && 
                    backlog.ProjectId == projectId))
                .ToListAsync();

            // Capture final sprint metrics BEFORE archiving or moving tasks.
            var finalSnapshot = await _snapshotService.RecordSnapshotAsync(
                projectId,
                boardId
            );

            if (finalSnapshot == null)
            {
                return Conflict(new
                {
                    message = "Unable to generate the final sprint snapshot."
                });
            }

            var movedTaskCount = 0;
            var now = DateTime.UtcNow;

            foreach (var task in sprintTasks)
            {
                var status = "toDo";

                if (task.TaskDetails is not null &&
                    task.TaskDetails.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object &&
                    task.TaskDetails.RootElement.TryGetProperty("status", out var statusElement) &&
                    statusElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    status = statusElement.GetString() ?? "toDo";
                }

                // Keep completed tasks on the finished sprint.
                if (string.Equals(status, "done", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(status, "completed", StringComparison.OrdinalIgnoreCase))
                {
                    task.IsArchived = true;
                    task.LastUpdatedAt = now;
                    continue;
                }

                task.BoardId = defaultBoard.BoardId;
                task.LastUpdatedAt = now;
                movedTaskCount++;
            }

            sprint.Status = "completed";
            sprint.ReportGeneratedAt = now;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Sprint ended successfully.",
                sprintId = sprint.BoardId,
                defaultBoardId = defaultBoard.BoardId,
                movedTaskCount
            });
        }

        // GET: api/projects/{projectId}/boards/{boardId}/snapshots
        [HttpGet("{boardId:int}/snapshots")]
        public async Task<IActionResult> GetSprintSnapshots(int projectId, int boardId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            // Verify project membership.
            var isProjectMember = await _context.ProjectMembers
                .AnyAsync(member =>
                    member.ProjectId == projectId &&
                    member.UserId == user.Id);

            if (!isProjectMember)
            {
                return Forbid();
            }

            // Verify that the requested board belongs to this project.
            // The default backlog board is not a sprint.
            var sprintExists = await _context.Boards
                .AsNoTracking()
                .AnyAsync(board =>
                    board.BoardId == boardId &&
                    board.ProjectId == projectId &&
                    board.Status != "default");

            if (!sprintExists)
            {
                return NotFound(new
                {
                    message = "The requested sprint was not found."
                });
            }

            // Retrieve snapshots in chronological order.
            var snapshots = await _context.SprintSnapshots
                .AsNoTracking()
                .Where(snapshot => snapshot.BoardId == boardId)
                .OrderBy(snapshot => snapshot.SnapshotDate)
                .Select(snapshot => new
                {
                    sprintSnapshotId = snapshot.SprintSnapshotId,
                    boardId = snapshot.BoardId,
                    snapshotDate = snapshot.SnapshotDate,

                    totalTaskCount = snapshot.TotalTaskCount,
                    completedTaskCount = snapshot.CompletedTaskCount,
                    toDoTaskCount = snapshot.ToDoTaskCount,
                    inProgressTaskCount = snapshot.InProgressTaskCount,
                    inReviewTaskCount = snapshot.InReviewTaskCount,
                    remainingTaskCount = snapshot.RemainingTaskCount
                })
                .ToListAsync();

            return Ok(snapshots);
        }
    }
}
