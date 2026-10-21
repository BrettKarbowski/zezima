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
    [Route("api/projects/{projectId:int}/boards")]
    [Authorize]
    public class BoardsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public BoardsController(
            AppDbContext context,
            UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetBoards(int projectId)
        {
            var userIdClaim = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var isMember = await _context.ProjectMembers.AnyAsync(
                pm => pm.ProjectId == projectId && pm.UserId == userId);

            if (!isMember)
                return Forbid();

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
                    sprintGoal = b.SprintGoal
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

            var projectExists = await _context.Projects
                .AnyAsync(p => p.ProjectId == projectId);

            if (!projectExists)
            {
                return NotFound(new
                {
                    message = "Project not found."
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
    }
}
