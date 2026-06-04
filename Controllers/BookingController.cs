using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{  
    public class BookingController : Controller              
    {
        private readonly ApplicationDbContext _context;          

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── INDEX (Consolidated Booking View + Search) ────────────────────────
        // Part 2C: consolidated view with Event and Venue data joined
        // Searchable by BookingID or Event Name
        public async Task<IActionResult> Index(string searchString)
        {
            var bookings = _context.Booking
                .Include(b => b.Event)
                    .ThenInclude(e => e!.Venue)
                .Include(b => b.Venue)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                string lower = searchString.Trim().ToLower();

                bookings = bookings.Where(b =>
                    b.BookingID.ToString().Contains(lower) ||
                    (b.Event != null && b.Event.EventName != null &&
                     b.Event.EventName.ToLower().Contains(lower)) ||
                    (b.Venue != null && b.Venue.VenueName != null &&
                     b.Venue.VenueName.ToLower().Contains(lower))
                );
            }

            ViewData["CurrentFilter"] = searchString;

            return View(await bookings.ToListAsync());
        }

        // ── CREATE GET ───────────────────────────────────────────────────────
        public IActionResult Create()
        {
            ViewData["Events"] = new SelectList(_context.Event, "EventID", "EventName");
            ViewData["Venues"] = new SelectList(_context.Venue, "VenueID", "VenueName");
            return View();
        }

        // ── CREATE POST ──────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            // Fetch the event to check its date
            var selectedEvent = await _context.Event
                .FirstOrDefaultAsync(e => e.EventID == booking.EventID);

            if (selectedEvent == null)
            {
                ModelState.AddModelError("", "The selected event was not found.");
            }
            else
            {
                // Part 2B: Double booking prevention
                // Check if the same venue already has a booking on the same date
                bool conflict = await _context.Booking
                    .Include(b => b.Event)
                    .AnyAsync(b =>
                        b.VenueID == booking.VenueID &&
                        b.Event!.EventDate.Date == selectedEvent.EventDate.Date);

                if (conflict)
                {
                    ModelState.AddModelError("",
                        $"⚠ Double booking detected: this venue is already reserved for " +
                        $"{selectedEvent.EventDate:dd MMM yyyy}. Please choose a different venue or date.");
                }
            }

            if (ModelState.IsValid)
            {
                booking.BookingDate = DateTime.Now;

                try
                {
                    _context.Add(booking);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Booking created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "A database error occurred. The venue may already be booked.");
                }
            }

            ViewData["Events"] = new SelectList(_context.Event, "EventID", "EventName", booking.EventID);
            ViewData["Venues"] = new SelectList(_context.Venue, "VenueID", "VenueName", booking.VenueID);
            return View(booking);
        }

        // ── DETAILS ──────────────────────────────────────────────────────────
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Booking
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        // ── EDIT GET ─────────────────────────────────────────────────────────
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Booking.FindAsync(id);
            if (booking == null) return NotFound();

            ViewData["Events"] = new SelectList(
                _context.Event, "EventID", "EventName", booking.EventID);
            ViewData["Venues"] = new SelectList(
                _context.Venue, "VenueID", "VenueName", booking.VenueID);

            return View(booking);
        }

        // ── EDIT POST ────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.BookingID) return NotFound();

            if (ModelState.IsValid)
            {
                // Re-check for double booking when editing (exclude self)
                var selectedEvent = await _context.Event
                    .FirstOrDefaultAsync(e => e.EventID == booking.EventID);

                if (selectedEvent != null)
                {
                    bool conflict = await _context.Booking
                        .Include(b => b.Event)
                        .AnyAsync(b =>
                            b.BookingID != booking.BookingID &&
                            b.VenueID == booking.VenueID &&
                            b.Event!.EventDate.Date == selectedEvent.EventDate.Date);

                    if (conflict)
                    {
                        ModelState.AddModelError("",
                            $"⚠ Double booking detected: this venue is already reserved for " +
                            $"{selectedEvent.EventDate:dd MMM yyyy}.");

                        ViewData["Events"] = new SelectList(
                            _context.Event, "EventID", "EventName", booking.EventID);
                        ViewData["Venues"] = new SelectList(
                            _context.Venue, "VenueID", "VenueName", booking.VenueID);

                        return View(booking);
                    }
                }

                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Booking updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Booking.Any(e => e.BookingID == booking.BookingID))
                        return NotFound();
                    throw;
                }
            }

            ViewData["Events"] = new SelectList(
                _context.Event, "EventID", "EventName", booking.EventID);
            ViewData["Venues"] = new SelectList(
                _context.Venue, "VenueID", "VenueName", booking.VenueID);

            return View(booking);
        }

        // ── DELETE GET ───────────────────────────────────────────────────────
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Booking
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);

            if (booking == null) return NotFound();

            return View(booking);
        }
          
        // ── DELETE POST ──────────────────────────────────────────────────────
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Booking.FindAsync(id);

            if (booking == null) return NotFound();

            _context.Booking.Remove(booking);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Booking deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}