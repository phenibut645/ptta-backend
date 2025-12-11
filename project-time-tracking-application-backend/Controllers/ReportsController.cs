using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_time_tracking_application_backend.Data;
using project_time_tracking_application_backend.Models;

namespace project_time_tracking_application_backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<UserProfile> _userManager;

        public ReportsController(ApplicationDbContext db, UserManager<UserProfile> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);

            IQueryable<TimeReport> query = _db.TimeReports.Include(r => r.User).Include(r => r.Project);

            if (!roles.Contains("Admin"))
            {
                query = query.Where(r => r.UserId == user.Id);
            }

            return Ok(await query.ToListAsync());
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var report = await _db.TimeReports.FindAsync(id);
            if (report == null) return NotFound();

            _db.TimeReports.Remove(report);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Add(TimeReport report)
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Contains("Admin") && report.UserId != user.Id)
                return Forbid();

            _db.TimeReports.Add(report);
            await _db.SaveChangesAsync();
            return Ok(report);
        }
    }
}
