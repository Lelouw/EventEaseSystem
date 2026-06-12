using System.ComponentModel.DataAnnotations;

namespace EventEaseSystem.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; } // Primary Key
        public int VenueId { get; set; } // Foreign Key
        [Display(Name = "Event Name")]
        public string EventName { get; set; }

        [Display(Name = "Event Date")]
        public DateTime EventDate { get; set; }
        public string Description { get; set; }
        [Display(Name = "Expected Number of Attendees ")]
        public int ExpectedAttendees { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        [Display(Name ="Event Type")]
        [Required(ErrorMessage = "Event Type is required.")]
        public string EventType { get; set; }

        [Display (Name = "Event Image")]
        public string? ImageUrl { get; set; }
        // Navigation Properties
        public virtual Venue? Venue { get; set; }
    }
}
