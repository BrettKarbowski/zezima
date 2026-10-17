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
    [Route("api/projects/{projectId:int}/sprints")]
    [Authorize]
    public class SprintsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public SprintsController(
            AppDbContext context,
            UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSprint(
            int projectId,
            [FromBody] CreateSprintRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest(new
                {
                    message = "A sprint name is required."
                });
            }

            if (request.EndDate.Date < request.StartDate.Date)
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

            var sprint = new Board
            {
                ProjectId = projectId,
                Name = request.Name.Trim(),
                StartDate = request.StartDate.Date,
                EndDate = request.EndDate.Date,
                SprintGoal = string.IsNullOrWhiteSpace(request.Goal)
                    ? null
                    : request.Goal.Trim(),
                Status = "active",
                IsArchived = false
            };

            _context.Boards.Add(sprint);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                boardId = sprint.BoardId,
                projectId = sprint.ProjectId,
                name = sprint.Name,
                startDate = sprint.StartDate,
                endDate = sprint.EndDate,
                goal = sprint.SprintGoal,
                status = sprint.Status,
                isArchived = sprint.IsArchived
            });
        }
    }
}
