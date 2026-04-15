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

        public async Task<IActionResult> Index()
        {
            var events = await _context.Event
                .Include(e => e.Venue)
                .ToListAsync();

            return View(events);
        }

        public IActionResult Create()
        {
            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event eventModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(eventModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName");
            return View(eventModel);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var eventModel = await _context.Event.FindAsync(id);

            if (eventModel == null)
                return NotFound();

            ViewBag.Venues = new SelectList(
                _context.Venue,
                "VenueID",
                "VenueName",
                eventModel.VenueID
            );

            return View(eventModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event eventModel)
        {
            if (id != eventModel.EventID)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(eventModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Venues = new SelectList(_context.Venue, "VenueID", "VenueName", eventModel.VenueID);
            return View(eventModel);
        }
    }
}