using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEaseSystem.Data;
using EventEaseSystem.Models;
using Microsoft.AspNetCore.Authorization;
using EventEaseSystem.Services;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace EventEaseSystem.Controllers
{
    [Authorize]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlogStorage _blogStorage;

        public EventsController(ApplicationDbContext context, BlogStorage blogStorage)
        {
            _context = context;
            _blogStorage = blogStorage;
        }

        // GET: Events
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Event.Include(e => e.Venue);

            ViewBag.EventTypes = GetEventTypes();
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(m => m.EventId == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            ViewData["VenueId"] = new SelectList(_context.Set<Venue>(), "VenueId", "VenueName");
            ViewBag.EventTypes = GetEventTypes();
            return View();
        }

        // POST: Events/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("EventId,VenueId,EventName,EventDate,Description,ExpectedAttendees,StartTime,EndTime,EventType,EventImageUrl")] Event @event,
            IFormFile? ImageFile)
        {
            if (ModelState.IsValid)
            {
                // Check if the selected venue already has an event on the same date
                bool isBooked = await _context.Event
                    .AnyAsync(e =>
                        e.VenueId == @event.VenueId &&
                        e.EventDate == @event.EventDate);

                if (isBooked)
                {
                    ModelState.AddModelError("", "This venue is already booked on the selected date.");

                    ViewData["VenueId"] = new SelectList(
                        _context.Set<Venue>(),
                        "VenueId",
                        "VenueName",
                        @event.VenueId);

                    ViewBag.EventTypes = GetEventTypes();

                    return View(@event);
                }

                // Upload event image to Azure Blob Storage if a file was selected
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    if (!IsValidImage(ImageFile))
                    {
                        ViewData["VenueId"] = new SelectList(
                            _context.Set<Venue>(),
                            "VenueId",
                            "VenueName",
                            @event.VenueId);

                        ViewBag.EventTypes = GetEventTypes();

                        return View(@event);
                    }

                    // Save image in Azure Blob Storage and store returned URL in database
                    @event.ImageUrl = await _blogStorage.UploadFileAsync(ImageFile);
                }

                _context.Add(@event);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Event created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["VenueId"] = new SelectList(
                _context.Set<Venue>(),
                "VenueId",
                "VenueName",
                @event.VenueId);

            ViewBag.EventTypes = GetEventTypes();

            return View(@event);
        }

        // Validates uploaded images before sending them to Azure Blob Storage
        private bool IsValidImage(IFormFile imageFile)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("ImageFile", "Only JPG, JPEG, PNG and WEBP files are allowed.");
                return false;
            }

            if (imageFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Image size cannot exceed 5MB.");
                return false;
            }

            return true;
        }
        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event.FindAsync(id);
            if (@event == null)
            {
                return NotFound();
            }
            ViewData["VenueId"] = new SelectList(_context.Set<Venue>(), "VenueId", "VenueName", @event.VenueId);
            ViewBag.EventTypes = GetEventTypes();
            return View(@event);
        }

        // POST: Events/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit( int id,[Bind("EventId,VenueId,EventName,EventDate,Description,ExpectedAttendees,StartTime,EndTime,EventType,EventImageUrl")] Event @event,IFormFile? ImageFile)
        {
            if (id != @event.EventId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingEvent = await _context.Event.FindAsync(id);

                if (existingEvent == null)
                {
                    return NotFound();
                }

                try
                {
                    existingEvent.VenueId = @event.VenueId;
                    existingEvent.EventName = @event.EventName;
                    existingEvent.EventDate = @event.EventDate;
                    existingEvent.Description = @event.Description;
                    existingEvent.ExpectedAttendees = @event.ExpectedAttendees;
                    existingEvent.StartTime = @event.StartTime;
                    existingEvent.EndTime = @event.EndTime;
                    existingEvent.EventType = @event.EventType;

                    // Only replace the image if the user uploaded a new one
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        if (!IsValidImage(ImageFile))
                        {
                            ViewData["VenueId"] = new SelectList(_context.Set<Venue>(), "VenueId", "VenueName", @event.VenueId);
                            ViewBag.EventTypes = GetEventTypes();
                            return View(@event);
                        }

                        // Delete old image from Azure Blob Storage
                        if (!string.IsNullOrEmpty(existingEvent.ImageUrl))
                        {
                            await _blogStorage.DeleteFileAsync(existingEvent.ImageUrl);
                        }

                        // Upload new image to Azure Blob Storage
                        existingEvent.ImageUrl = await _blogStorage.UploadFileAsync(ImageFile);
                    }

                    // If no new image was uploaded, the old EventImageUrl stays unchanged

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Event updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.EventId))
                    {
                        return NotFound();
                    }

                    throw;
                }
            }

            ViewData["VenueId"] = new SelectList(_context.Set<Venue>(), "VenueId", "VenueName", @event.VenueId);
            ViewBag.EventTypes = GetEventTypes();

            return View(@event);
        }
        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(m => m.EventId == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @event = await _context.Event
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (@event == null)
            {
                return RedirectToAction(nameof(Index));
            }

            // Check if this event is linked to any booking
            bool hasBooking = await _context.Booking
                .AnyAsync(b => b.EventId == id);

            if (hasBooking)
            {
                TempData["Error"] = "Cannot delete this event because it has a booking linked to it.";

                // Return to the same Delete page so the modal can show there
                return View("Delete", @event);
            }

            // Delete event image from Azure Blob Storage if it exists
            if (!string.IsNullOrEmpty(@event.ImageUrl))
            {
                await _blogStorage.DeleteFileAsync(@event.ImageUrl);
            }

            _context.Event.Remove(@event);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Event deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id)
        {
            return _context.Event.Any(e => e.EventId == id);
        }


        //predefined categories for dropdown
        private List<SelectListItem> GetEventTypes()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Conference", Text = "Conference" },
                new SelectListItem { Value = "Workshop", Text = "Workshop" },
                new SelectListItem { Value = "Seminar", Text = "Seminar" },
                new SelectListItem { Value = "Concert", Text = "Concert" },
                new SelectListItem { Value = "Festival", Text = "Festival" },
                new SelectListItem { Value = "Wedding", Text = "Wedding " },
                 new SelectListItem { Value = "Birthday", Text = "Birthday" },
                new SelectListItem { Value = "Other", Text = "Other" }
            };
        }
    }
}
