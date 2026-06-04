using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Venue
    {
        [Key]
        public int VenueID { get; set; }

        [Required(ErrorMessage = "Venue name is required.")]
        [StringLength(150)]
        [Display(Name = "Venue Name")]
        public string? VenueName { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(250)]
        public string? Location { get; set; }

        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be at least 1.")]
        public int Capacity { get; set; }

        [Display(Name = "Image")]
        public string? ImageUrl { get; set; }

        /// <summary> 
        /// Holds the uploaded file during form submission.
        /// [NotMapped] so EF Core does not try to persist this to the database.
        /// </summary>
        [NotMapped]
        [Display(Name = "Upload Image")]
        public IFormFile? ImageFile { get; set; }

        // Navigation property — a venue can have many bookings
        public ICollection<Booking>? Bookings { get; set; }
    }
}