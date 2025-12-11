namespace project_time_tracking_application_backend.DTOs
{
    public class TimeReportCreateDto
    {
        public int ProjectId { get; set; }
        public int ActivityId { get; set; }
        public DateTime Date { get; set; }
        public decimal Hours { get; set; }
        public string Description { get; set; }
    }

    public class TimeReportDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int ActivityId { get; set; }
        public string UserId { get; set; }
        public DateTime Date { get; set; }
        public decimal Hours { get; set; }
        public string Description { get; set; }
        public bool Approved { get; set; }
    }
}
