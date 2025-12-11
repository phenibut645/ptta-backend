using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using project_time_tracking_application_backend.Models;
using System.Reflection.Emit;

namespace project_time_tracking_application_backend.Data
{
    public class ApplicationDbContext : IdentityDbContext<UserProfile>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<ProjectUser> ProjectUsers { get; set; }
        public DbSet<TimeReport> TimeReports { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Rename Identity tables to remove AspNet prefix
            builder.Entity<UserProfile>().ToTable("Users");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>().ToTable("Roles");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>().ToTable("UserRoles");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>().ToTable("UserTokens");

            // Ignore unused Identity tables (UserClaims, UserLogins, RoleClaims)
            builder.Ignore<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>();
            builder.Ignore<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>();
            builder.Ignore<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>();

            builder.Entity<Activity>()
                .HasOne(a => a.Project)
                .WithMany(p => p.Activities)
                .HasForeignKey(a => a.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProjectUser>()
                .HasOne(pu => pu.Project)
                .WithMany(p => p.ProjectUsers)
                .HasForeignKey(pu => pu.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<TimeReport>()
                .HasOne(tr => tr.Activity)
                .WithMany()
                .HasForeignKey(tr => tr.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<TimeReport>()
                .HasOne(tr => tr.Project)
                .WithMany()
                .HasForeignKey(tr => tr.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TimeReport>()
                .HasOne(tr => tr.User)
                .WithMany()
                .HasForeignKey(tr => tr.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
