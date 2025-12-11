using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using project_time_tracking_application_backend.Data;
using project_time_tracking_application_backend.DTOs;
using project_time_tracking_application_backend.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace project_time_tracking_application_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<UserProfile> _userManager;
        public ProjectsController(ApplicationDbContext db, UserManager<UserProfile> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Get()
        {
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
                
            var isAdmin = User.IsInRole("Admin");
            if (isAdmin)
            {
                var all = await _db.Projects
                    .Include(p => p.Activities)
                    .Include(p => p.ProjectUsers)
                    .ThenInclude(pu => pu.User)
                    .ToListAsync();
                return Ok(all);
            }
            
            var projects = await _db.ProjectUsers
                .Where(pu => pu.UserId == userId)
                .Include(pu => pu.Project)
                    .ThenInclude(p => p.Activities)
                .Include(pu => pu.Project)
                    .ThenInclude(p => p.ProjectUsers)
                        .ThenInclude(pu => pu.User)
                .Select(pu => pu.Project)
                .ToListAsync();
            return Ok(projects);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] ProjectCreateDto dto)
        {
            var p = new Project { Name = dto.Name };
            _db.Projects.Add(p);
            await _db.SaveChangesAsync();
            return Ok(p);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Projects.FindAsync(id);
            if (p == null) return NotFound();
            _db.Projects.Remove(p);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("{projectId}/activities")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddActivity(int projectId, [FromBody] ActivityCreateDto dto)
        {
            var p = await _db.Projects.FindAsync(projectId);
            if (p == null) return NotFound();
            var a = new Activity { Name = dto.Name, ProjectId = projectId };
            _db.Activities.Add(a);
            await _db.SaveChangesAsync();
            return Ok(a);
        }

        [HttpDelete("{projectId}/activities/{activityId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveActivity(int projectId, int activityId)
        {
            var a = await _db.Activities.FirstOrDefaultAsync(x => x.Id == activityId && x.ProjectId == projectId);
            if (a == null) return NotFound();
            _db.Activities.Remove(a);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("{projectId}/users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddUserToProject(int projectId, [FromBody] AddUserToProjectDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null) return NotFound("user");
            var exists = await _db.ProjectUsers.AnyAsync(pu => pu.ProjectId == projectId && pu.UserId == dto.UserId);
            if (exists) return BadRequest("exists");
            var pu = new ProjectUser { ProjectId = projectId, UserId = dto.UserId };
            _db.ProjectUsers.Add(pu);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{projectId}/users/{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveUserFromProject(int projectId, string userId)
        {
            var pu = await _db.ProjectUsers.FirstOrDefaultAsync(p => p.ProjectId == projectId && p.UserId == userId);
            if (pu == null) return NotFound();
            _db.ProjectUsers.Remove(pu);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
