namespace project_time_tracking_application_backend.Models
{
    public class ProjectUser
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; }
        public string UserId { get; set; }
        public UserProfile User { get; set; }
    }
}
