using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEaseSystem.Data;
using EventEaseSystem.Models;
using EventEaseSystem.Services;
using Microsoft.AspNetCore.Authorization;

namespace EventEaseSystem.Controllers
{
    [Authorize]
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlogStorage _blogStorage;

        public VenuesController(ApplicationDbContext context, BlogStorage blogStorage)
        {
            _context = context;
            _blogStorage = blogStorage;
        }

        // GET: Venues
        public async Task<IActionResult> Index()
        {
            return View(await _context.Venue.ToListAsync());
        }

        // GET: Venues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venue
                .FirstOrDefaultAsync(m => m.VenueId == id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // GET: Venues/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Venues/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VenueId,VenueName,Location,Capacity,ImageUrl")] Venue venue, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    string imageUrl = await _blogStorage.UploadFileAsync(imageFile);
                    venue.ImageUrl = imageUrl;
                }

                _context.Add(venue);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // GET: Venues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venue.FindAsync(id);
            if (venue == null)
            {
                return NotFound();
            }
            return View(venue);
        }

        // POST: Venues/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Venue venue, IFormFile? ImageFile)
        {
            if (id != venue.VenueId)
                return NotFound();

            if (ModelState.IsValid)
            {
                var existingVenue = await _context.Venue.FindAsync(id);
                if (existingVenue == null)
                    return NotFound();

                // Update fields
                existingVenue.VenueName = venue.VenueName;
                existingVenue.Location = venue.Location;
                existingVenue.Capacity = venue.Capacity;

                // IMAGE UPDATE LOGIC
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    if (!IsValidImage(ImageFile))
                        return View(existingVenue);

                    // ✅ DELETE OLD IMAGE FROM AZURE (PUT IT HERE)
                    if (!string.IsNullOrEmpty(existingVenue.ImageUrl))
                    {
                        await _blogStorage.DeleteFileAsync(existingVenue.ImageUrl);
                    }

                    // Upload new image to Azure
                    existingVenue.ImageUrl = await _blogStorage.UploadFileAsync(ImageFile);
                }
                // else: keep existing image unchanged

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(venue);
        }

        private bool IsValidImage(IFormFile imageFile)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(imageFile.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("", "Only JPG, JPEG, PNG or WEBP images are allowed.");
                return false;
            }

            if (imageFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("", "Image size cannot exceed 5MB.");
                return false;
            }

            return true;
        }

        // GET: Venues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venue
                .FirstOrDefaultAsync(m => m.VenueId == id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // POST: Venues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venue
                .FirstOrDefaultAsync(v => v.VenueId == id);

            if (venue == null)
            {
                return RedirectToAction(nameof(Index));
            }

            // Check if this venue has events linked to it
            bool hasEvents = await _context.Event
                .AnyAsync(e => e.VenueId == id);

            // Check if this venue has bookings linked to it
            bool hasBookings = await _context.Booking
                .AnyAsync(b => b.VenueId == id);

            if (hasEvents || hasBookings)
            {
                TempData["Error"] = "Cannot delete this venue because it has active events or bookings linked to it.";

                // Return to the same Delete page so the modal can show there
                return View("Delete", venue);
            }

            // Delete venue image from Azure Blob Storage if it exists
            if (!string.IsNullOrEmpty(venue.ImageUrl))
            {
                await _blogStorage.DeleteFileAsync(venue.ImageUrl);
            }

            _context.Venue.Remove(venue);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Venue deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private bool VenueExists(int id)
        {
            return _context.Venue.Any(e => e.VenueId == id);
        }
    }
}
