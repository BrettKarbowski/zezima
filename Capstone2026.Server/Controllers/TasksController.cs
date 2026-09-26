using Capstone2026.Server.Data;
using Capstone2026.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Capstone2026.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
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
    }
}
