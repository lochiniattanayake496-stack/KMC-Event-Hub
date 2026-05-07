namespace KMC.EventService.DTOs
{
    public class EventReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Location { get; set; } = string.Empty;

        
        public string Status { get; set; } = "Published";
        public string OrganizerId { get; set; } = string.Empty; 
        public string? Venue { get; set; }
        public bool IsPublic { get; set; }
    }
}