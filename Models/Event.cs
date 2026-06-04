using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Event
    {
        [Key]
        public int EventID { get; set; }

        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(200)]
        [Display(Name = "Event Name")]
        public string? EventName { get; set; }

        [Required(ErrorMessage = "Event date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Event Date")]
        public DateTime EventDate { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        // Optional venue association — event can be loaded before venue is booked
        public int? VenueID { get; set; } 
        public Venue? Venue { get; set; }

        // Navigation property
        public ICollection<Booking>? Bookings { get; set; }
    }
}