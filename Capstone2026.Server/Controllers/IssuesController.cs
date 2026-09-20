using Microsoft.AspNetCore.Mvc;

namespace Capstone2026.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class IssuesController : ControllerBase
    {
        // GET: /issues
        [HttpGet]
        public IActionResult GetAllIssues()
        {
            // Logic to retrieve all issues from the database or any data source
            return Ok();
        }
    }
}
