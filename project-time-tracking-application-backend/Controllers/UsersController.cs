using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using project_time_tracking_application_backend.Data;
using project_time_tracking_application_backend.Models;

namespace project_time_tracking_application_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<UserProfile> _userManager;
        private readonly ApplicationDbContext _db;
        public UsersController(UserManager<UserProfile> userManager, ApplicationDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userManager.Users.ToListAsync();
            return Ok(users.Select(u => new { u.Id, u.Email, u.UserName }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var u = await _userManager.FindByIdAsync(id);
            if (u == null) return NotFound();
            var res = await _userManager.DeleteAsync(u);
            if (!res.Succeeded) return BadRequest(res.Errors.Select(e => e.Description));
            var pus = _db.ProjectUsers.Where(p => p.UserId == id);
            _db.ProjectUsers.RemoveRange(pus);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
