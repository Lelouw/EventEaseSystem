using System.ComponentModel.DataAnnotations;

namespace EventEaseSystem.Models
{
    public class Venue
    {
        public int VenueId { get; set; }

        [Display(Name = "Venue Name")]
        public string VenueName { get; set; }
        public string Location { get; set; }
        public int Capacity { get; set; }
        public string? ImageUrl { get; set; }
        public bool Availability { get; set; } = true;


        // Navigation Properties
        public virtual ICollection<Event>? Events { get; set; }
        public virtual ICollection<Booking>? Booking { get; set; }
    }
}
