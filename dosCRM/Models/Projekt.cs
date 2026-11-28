namespace dosCRM.Core.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public int CustomerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Aktiv";
    }
}