using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Managing.Models;

namespace Managing.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ManagerContext _context;

        public DashboardController(ManagerContext context)
        {
            _context = context;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalProjects = await _context.Projects.CountAsync();
            var totalTasks = await _context.Tasks.CountAsync();

            return Ok(new
            {
                totalUsers,
                totalProjects,
                totalTasks
            });
        }
    }
}