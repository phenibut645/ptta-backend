namespace project_time_tracking_application_backend.DTOs
{
    public class ProjectCreateDto
    {
        public string Name { get; set; }
    }

    public class ActivityCreateDto
    {
        public string Name { get; set; }
    }

    public class AddUserToProjectDto
    {
        public string UserId { get; set; }
    }
}
