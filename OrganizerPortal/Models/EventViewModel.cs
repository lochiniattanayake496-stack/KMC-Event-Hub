using System.ComponentModel.DataAnnotations;

namespace OrganizerPortal.Models
{
    public class EventViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event Title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location/City is required")]
        public string Location { get; set; } = string.Empty;

        public string? Venue { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        public DateTime EventDate { get; set; }
        public string? Description { get; set; }

        // --- ORGANIZER PORTAL SPECIFIC FIELDS ---

        [Display(Name = "Make Event Public?")]
        public bool IsPublic { get; set; } = false; 

       
        public string? OrganizerId { get; set; }

        public string Status { get; set; } = "Published";
    }
}