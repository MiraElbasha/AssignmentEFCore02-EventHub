namespace EventHub.Models
{
    public class Organizer
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? CompanyName { get; set; }

        public bool IsVerified { get; set; }

        // One-to-One
        public OrganizerProfile Profile { get; set; }
    }
}