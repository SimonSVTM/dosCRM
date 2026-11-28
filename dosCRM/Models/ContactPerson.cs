namespace dosCRM.Core.Models
{
    public class ContactPerson
    {
        public int ContactPersonId { get; set; }
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? JobTitle { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}