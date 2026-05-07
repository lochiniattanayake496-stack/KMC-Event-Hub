using System.ComponentModel.DataAnnotations;

namespace KMC.EventWeb.Models
{
    public class EventViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event Title is required")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } = string.Empty;

        public string? Venue { get; set; }

       
        public string? OrganizerId { get; set; }

        [Required(ErrorMessage = "Please select a date")]
        [Display(Name = "Event Date")]
        public DateTime EventDate { get; set; } = DateTime.Now;

        public string? Description { get; set; }

        public string Status { get; set; } = "Published";
        public bool IsPublic { get; set; } = true;
    }
}