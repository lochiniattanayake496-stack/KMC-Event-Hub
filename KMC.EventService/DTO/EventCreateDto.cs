using System.ComponentModel.DataAnnotations;

namespace KMC.EventService.DTOs
{
    public class EventCreateDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public string Location { get; set; }

        public int MaxCapacity { get; set; }

        [Required]
        public string OrganizerId { get; set; }

       
        public string Status { get; set; } = "Published";
        public bool IsPublic { get; set; }
    }
}