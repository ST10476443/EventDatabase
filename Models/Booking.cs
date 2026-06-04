using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [Required(ErrorMessage = "Please select an event.")]
        [Display(Name = "Event")]
        public int EventID { get; set; }
        public Event? Event { get; set; }

        [Required(ErrorMessage = "Please select a venue.")]
        [Display(Name = "Venue")]
        public int VenueID { get; set; }
        public Venue? Venue { get; set; }

        [Display(Name = "Booking Date")] 
        public DateTime BookingDate { get; set; } = DateTime.Now;
    }
}