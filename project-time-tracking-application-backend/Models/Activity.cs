namespace project_time_tracking_application_backend.Models
{

    public class Activity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; }
    }
    

}
