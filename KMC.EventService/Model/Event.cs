using System.ComponentModel.DataAnnotations;

namespace KMC.EventService.Model
{
    public class Event
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public string Location { get; set; }

        public string? Venue { get; set; } 

        public int MaxCapacity { get; set; } = 100;

        [Required]
        public string Status { get; set; } = "Published";

        
        public string OrganizerId { get; set; } = "DefaultOrganizer";

        public bool IsPublic { get; set; } = false;

    }
}