using System.Diagnostics;

namespace project_time_tracking_application_backend.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Activity> Activities { get; set; }
        public ICollection<ProjectUser> ProjectUsers { get; set; }
    }
}
