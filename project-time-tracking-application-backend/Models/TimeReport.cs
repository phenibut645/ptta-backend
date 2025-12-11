namespace project_time_tracking_application_backend.Models
{
     public class TimeReport
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; }
        public int ActivityId { get; set; }
        public Activity Activity { get; set; }
        public string UserId { get; set; }
        public UserProfile User { get; set; }
        public DateTime Date { get; set; }
        public decimal Hours { get; set; }
        public string Description { get; set; }
        public bool Approved { get; set; }
    }
}
