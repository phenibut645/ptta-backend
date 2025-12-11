using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_time_tracking_application_backend.Data;
using project_time_tracking_application_backend.DTOs;
using project_time_tracking_application_backend.Models;

namespace project_time_tracking_application_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimeReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public TimeReportsController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
                
            var isAdmin = User.IsInRole("Admin");
            if (isAdmin)
            {
                var all = await _db.TimeReports.Include(tr => tr.Project).Include(tr => tr.Activity).Include(tr => tr.User).ToListAsync();
                return Ok(all);
            }
            var self = await _db.TimeReports.Where(tr => tr.UserId == userId).Include(tr => tr.Project).Include(tr => tr.Activity).ToListAsync();
            return Ok(self);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] TimeReportCreateDto dto)
        {
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            
            // Проверяем, существует ли пользователь в базе данных
            var userExists = await _db.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                return BadRequest(new { error = "User not found in database", userId = userId });
            }
            
            // Проверяем, существует ли проект
            var projectExists = await _db.Projects.AnyAsync(p => p.Id == dto.ProjectId);
            if (!projectExists)
            {
                return BadRequest(new { error = "Project not found", projectId = dto.ProjectId });
            }
            
            // Проверяем, существует ли активность
            var activityExists = await _db.Activities.AnyAsync(a => a.Id == dto.ActivityId);
            if (!activityExists)
            {
                return BadRequest(new { error = "Activity not found", activityId = dto.ActivityId });
            }
            
            var isAdmin = User.IsInRole("Admin");
            
            if (!isAdmin)
            {
                var isMember = await _db.ProjectUsers.AnyAsync(pu => pu.ProjectId == dto.ProjectId && pu.UserId == userId);
                if (!isMember) return Forbid();
            }
            
            var tr = new TimeReport
            {
                ProjectId = dto.ProjectId,
                ActivityId = dto.ActivityId,
                UserId = userId,
                Date = dto.Date,
                Hours = dto.Hours,
                Description = dto.Description,
                Approved = false
            };
            _db.TimeReports.Add(tr);
            await _db.SaveChangesAsync();
            return Ok(tr);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
                
            var isAdmin = User.IsInRole("Admin");
            var tr = await _db.TimeReports.FindAsync(id);
            if (tr == null) return NotFound();
            if (!isAdmin)
            {
                if (tr.UserId != userId) return Forbid();
                if (tr.Approved) return BadRequest("Cannot delete approved report");
            }
            _db.TimeReports.Remove(tr);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("{id}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var tr = await _db.TimeReports.FindAsync(id);
            if (tr == null) return NotFound();
            tr.Approved = true;
            await _db.SaveChangesAsync();
            return Ok(tr);
        }
    }
}
