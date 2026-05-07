using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace KMC.EventService.Model
{
    public class Registration
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

       
        [ForeignKey("EventId")]
        public virtual Event? Event { get; set; }

        [Required]
        public string ParticipantName { get; set; }

        [Required]
        [EmailAddress]
        public string ParticipantEmail { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}