using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectEventBooking.Data;
using ProjectEventBooking.Models;
using ProjectEventBooking.ViewModels;

namespace ProjectEventBooking.Controllers
{
    public class EventController : Controller
    {
        private readonly AppDbContext _db;
        public EventController(AppDbContext db) => _db = db;

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

        public async Task<IActionResult> Index()
        {
            var list = await _db.Events.OrderBy(e => e.Date).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            bool booked = false;
            if (CurrentUserId.HasValue)
            {
                booked = await _db.Bookings.AnyAsync(b => b.EventId == id && b.UserId == CurrentUserId.Value);
            }

            var vm = new EventDetailsVM
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                OrganizerName = ev.OrganizerName,
                UserHasBooked = booked
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!CurrentUserId.HasValue) return RedirectToAction("Login", "Account");
            return View(new Event { Date = DateTime.Today.AddDays(1) });
        }

        [HttpPost]
        public async Task<IActionResult> Create(Event model)
        {
            if (!CurrentUserId.HasValue) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(model);
            _db.Events.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!CurrentUserId.HasValue) return RedirectToAction("Login", "Account");
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Event model)
        {
            if (!CurrentUserId.HasValue) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(model);
            _db.Events.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!CurrentUserId.HasValue) return RedirectToAction("Login", "Account");
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!CurrentUserId.HasValue) return RedirectToAction("Login", "Account");
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            _db.Events.Remove(ev);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}