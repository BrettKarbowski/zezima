using Capstone2026.Server.Data;
using Capstone2026.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Capstone2026.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public ProjectController(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> CreateProject()
        {
            return null;
        }

        public async Task<IActionResult> GetUsersProjects()
        {
            return null;
        }

        public async Task<IActionResult> GetOneProject()
        {
            return null;
        }

        public async Task<IActionResult> UpdateProject()
        {
            return null;
        }

        public async Task<IActionResult> ArchiveProject()
        {
            return null;
        }
    }
}
