using System.ComponentModel.DataAnnotations;

namespace KMC.EventWeb.Models
{
    public class RegistrationViewModel
    {
        [Required]
        public int EventId { get; set; }

        
        public string? EventName { get; set; }

        [Required(ErrorMessage = "Please enter your full name")]
        [Display(Name = "Full Name")]
        [StringLength(100, MinimumLength = 2)]
        public string ParticipantName { get; set; }

        [Required(ErrorMessage = "Please enter your email address")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Email Address")]
        public string ParticipantEmail { get; set; }

        
        [Required(ErrorMessage = "Phone number is required for emergency contact")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Organization / School")]
        public string? Organization { get; set; }

        [Display(Name = "Special Requirements / Dietary Notes")]
        [DataType(DataType.MultilineText)]
        public string? SpecialNotes { get; set; }
    }
}