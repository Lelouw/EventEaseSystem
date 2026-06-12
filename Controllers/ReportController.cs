using EventEaseSystem.Data;
using EventEaseSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEaseSystem.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Report
        public async Task<IActionResult> Index()
        {
            var model = new AdminReportViewModel();

            model.TotalEvents = await _context.Event.CountAsync();

            model.UpcomingEvents = await _context.Event
                .CountAsync(e => e.EventDate >= DateTime.Today);

            model.PastEvents = await _context.Event
                .CountAsync(e => e.EventDate < DateTime.Today);

            model.TotalVenues = await _context.Venue.CountAsync();

            model.AvailableVenues = await _context.Venue
                .CountAsync(v => v.Availability);

            model.UnavailableVenues = await _context.Venue
                .CountAsync(v => !v.Availability);

            model.TotalBookings = await _context.Booking.CountAsync();

            model.ApprovedBookings = await _context.Booking
                .CountAsync(b => b.Status == "Approved");

            model.PendingBookings = await _context.Booking
                .CountAsync(b => b.Status == "Pending");

            model.RejectedBookings = await _context.Booking
                .CountAsync(b => b.Status == "Rejected");

            model.TotalCapacity = await _context.Venue
                .SumAsync(v => v.Capacity);

            model.MostBookedVenue = await _context.Booking
                .Include(b => b.Venue)
                .GroupBy(b => b.Venue.VenueName)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefaultAsync() ?? "No bookings yet";

            model.RecentBookings = await _context.Booking
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToListAsync();

            model.RecentEvents = await _context.Event
                .Include(e => e.Venue)
                .OrderByDescending(e => e.EventDate)
                .Take(5)
                .ToListAsync();

            return View(model);
        }
    }
}