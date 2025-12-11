using Microsoft.AspNetCore.Identity;

namespace project_time_tracking_application_backend.Models
{
    public class UserProfile : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public double WorkHours { get; set; }
    }
}
