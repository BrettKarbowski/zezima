using Capstone2026.Server.Data;
using Capstone2026.Server.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Capstone2026.Server.Services
{
    public class SprintSnapshotService
    {
        private readonly AppDbContext _context;

        public SprintSnapshotService(AppDbContext context)
        {
            _context = context;
        }

        public async System.Threading.Tasks.Task<SprintSnapshot?> RecordSnapshotAsync(int projectId, int boardId)
        {
            // Only record snapshots for an active sprint.
            var board = await _context.Boards.FirstOrDefaultAsync(b =>
                b.BoardId == boardId &&
                b.ProjectId == projectId &&
                !b.IsArchived &&
                b.Status != null &&
                b.Status.ToLower() == "active");

            if (board == null)
            {
                return null;
            }

            // Include archived tasks that still belong to this sprint.
            var sprintTasks = await _context.Tasks
                .AsNoTracking()
                .Where(task => 
                    task.BoardId == boardId &&
                    _context.Backlogs.Any(backlog => 
                        backlog.BacklogId == task.BacklogId && 
                        backlog.ProjectId == projectId))
                .ToListAsync();

            int todoCount = 0;
            int inProgressCount = 0;
            int inReviewCount = 0;
            int completedCount = 0;

            foreach (var task in sprintTasks)
            {
                var status = GetTaskStatus(task);

                switch (status)
                {
                    case "todo":
                        todoCount++;
                        break;

                    case "inprogress":
                        inProgressCount++;
                        break;

                    case "review":
                    case "inreview":
                        inReviewCount++;
                        break;

                    case "done":
                    case "completed":
                        completedCount++;
                        break;
                }
            }

            var totalTaskCount = sprintTasks.Count;

            var remainingTaskCount =
                todoCount + inProgressCount + inReviewCount;

            // Retrieve the previous snapshot to detect scope changes.
            var previousSnapshot = await _context.SprintSnapshots
                .AsNoTracking()
                .Where(snapshot => snapshot.BoardId == boardId)
                .OrderByDescending(snapshot => snapshot.SnapshotDate)
                .ThenByDescending(snapshot => snapshot.SprintSnapshotId)
                .FirstOrDefaultAsync();

            if (previousSnapshot == null)
            {
                // The first snapshot establishes the initial sprint scope.
                if (board.PlannedTaskCount == 0)
                {
                    board.PlannedTaskCount = totalTaskCount;
                }
            }
            else
            {
                // Track tasks added to or removed from the sprint.
                var scopeDifference =
                    totalTaskCount - previousSnapshot.TotalTaskCount;

                if (scopeDifference > 0)
                {
                    board.AddedTaskCount += scopeDifference;
                }
                else if (scopeDifference < 0)
                {
                    board.RemovedTaskCount += Math.Abs(scopeDifference);
                }
            }

            // Update the current sprint metrics.
            board.CompletedTaskCount = completedCount;
            board.ToDoTaskCount = todoCount;
            board.InProgressTaskCount = inProgressCount;
            board.InReviewTaskCount = inReviewCount;

            // Calculate completion against the adjusted sprint scope.
            var adjustedScope = Math.Max(
                0,
                board.PlannedTaskCount +
                board.AddedTaskCount -
                board.RemovedTaskCount
            );

            board.CompletionRate = adjustedScope > 0
                ? Math.Round(
                    (decimal)completedCount / adjustedScope * 100m,
                    2)
                : 0m;

            // Create the historical snapshot.
            var snapshot = new SprintSnapshot
            {
                BoardId = boardId,
                SnapshotDate = DateTime.UtcNow,

                TotalTaskCount = totalTaskCount,
                CompletedTaskCount = completedCount,

                ToDoTaskCount = todoCount,
                InProgressTaskCount = inProgressCount,
                InReviewTaskCount = inReviewCount,

                RemainingTaskCount = remainingTaskCount
            };

            _context.SprintSnapshots.Add(snapshot);

            await _context.SaveChangesAsync();

            return snapshot;
        }

        private static string GetTaskStatus(Capstone2026.Server.Models.Task task)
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
