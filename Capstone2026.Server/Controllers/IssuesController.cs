using Capstone2026.Server.Data;
using Capstone2026.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Capstone2026.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IssuesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public IssuesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /issues
        [HttpGet]
        public async Task<IActionResult> GetIssues()
        {
            // Logic to retrieve all issues from the database or any data source
            var issues = await _context.Issues
                .Include(issue => issue.Assignments)
                    .ThenInclude(assignment => assignment.User)
                .OrderBy(issue => issue.IssueId)
                .ToListAsync();

            return Ok(issues);
        }
    }
}
