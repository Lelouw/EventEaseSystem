using System.ComponentModel.DataAnnotations;

namespace EventEaseSystem.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; } // Primary Key
        public int VenueId { get; set; } // Foreign Key
        public int EventId { get; set; } // Foreign Key
        public string UserId { get; set; }  // Foreign Key
        [Display(Name ="Customer Name")]
        public string CustomerName { get; set; }

        public DateTime BookingDate { get; set; }
        public string Status { get; set; } // 'Pending', 'Confirmed'
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual Venue? Venue { get; set; }
        public virtual Event? Event { get; set; }
        public virtual ApplicationUser? ApplicationUser { get; set; }
    }
}
