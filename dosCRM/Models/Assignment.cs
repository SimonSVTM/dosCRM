namespace dosCRM.Core.Models
{
    public class Assignment
    {
        public int AssignmentId { get; set; }
        public int CustomerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Aktiv";
    }
}