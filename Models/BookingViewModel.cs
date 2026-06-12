namespace EventEaseSystem.Models
{
    public class BookingViewModel
    {
        public int BookingId { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public string VenueName { get; set; }
        public string CustomerName { get; set; }
        public DateTime BookingDate { get; set; }
        public int Capacity { get; set; }
        public int ExpectedAttendees { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }

        // New fields for Part 3 filtering and images
        public string? EventType { get; set; }
        public string? ImageUrl { get; set; }
        public string? VenueImageUrl { get; set; }
        public bool VenueAvailability { get; set; }
    }
}
