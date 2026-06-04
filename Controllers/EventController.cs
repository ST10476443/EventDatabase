using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context; 

        public EventController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── INDEX ────────────────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var events = await _context.Event
                .Include(e => e.Venue) 
                .ToListAsync();  

            return View(events);
        }

        // ── CREATE GET ───────────────────────────────────────────────────────
        public IActionResult Create()
        {
            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName");
            return View();
        }

        // ── CREATE POST ──────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event eventModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(eventModel);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Event created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName");
            return View(eventModel);
        }

        // ── EDIT GET ─────────────────────────────────────────────────────────
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var eventModel = await _context.Event.FindAsync(id);
            if (eventModel == null) return NotFound();

            ViewBag.Venues = new SelectList(
                _context.Venue, "VenueID", "VenueName", eventModel.VenueID);

            return View(eventModel);
        }

        // ── EDIT POST ────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event eventModel)
        {
            if (id != eventModel.EventID) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(eventModel);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Event updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName", eventModel.VenueID);
            return View(eventModel);
        }

        // ── DELETE GET ───────────────────────────────────────────────────────
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var eventModel = await _context.Event
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (eventModel == null) return NotFound();

            // Guard: block deletion if bookings exist
            var hasBookings = await _context.Booking.AnyAsync(b => b.EventID == id);
            if (hasBookings)
            {
                TempData["ErrorMessage"] = "Cannot delete this event because it has active bookings. Please remove those bookings first.";
                return RedirectToAction(nameof(Index));
            }

            return View(eventModel);
        }

        // ── DELETE POST ──────────────────────────────────────────────────────
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventModel = await _context.Event.FindAsync(id);
            if (eventModel == null) return NotFound();

            var hasBookings = await _context.Booking.AnyAsync(b => b.EventID == id);
            if (hasBookings)
            {
                TempData["ErrorMessage"] = "Cannot delete this event because it has active bookings.";
                return RedirectToAction(nameof(Index));
            }

            _context.Event.Remove(eventModel);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Event deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ── DETAILS ──────────────────────────────────────────────────────────
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var eventModel = await _context.Event
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (eventModel == null) return NotFound();

            return View(eventModel);
        }
    }
}