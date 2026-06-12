namespace EventEaseSystem.Models
{
    public class AdminReportViewModel
    {
        public int TotalEvents { get; set; }
        public int UpcomingEvents { get; set; }
        public int PastEvents { get; set; }

        public int TotalVenues { get; set; }
        public int AvailableVenues { get; set; }
        public int UnavailableVenues { get; set; }

        public int TotalBookings { get; set; }
        public int ApprovedBookings { get; set; }
        public int PendingBookings { get; set; }
        public int RejectedBookings { get; set; }

        public string MostBookedVenue { get; set; }

        public int TotalCapacity { get; set; }

        public List<Booking> RecentBookings { get; set; }

        public List<Event> RecentEvents { get; set; }
    }
}
