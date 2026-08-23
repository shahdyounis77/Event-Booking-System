using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectEventBooking.Data;
using ProjectEventBooking.Models;

namespace ProjectEventBooking.Controllers
{
    public class BookingController : Controller
    {
        private readonly AppDbContext _db;
        public BookingController(AppDbContext db) => _db = db;

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

        public async Task<IActionResult> Book(int id)
        {
            if (!CurrentUserId.HasValue) return RedirectToAction("Login", "Account");

            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();

            var exists = await _db.Bookings.AnyAsync(b => b.EventId == id && b.UserId == CurrentUserId.Value);
            if (!exists)
            {
                _db.Bookings.Add(new Booking { EventId = id, UserId = CurrentUserId!.Value });
                await _db.SaveChangesAsync();
            }
            TempData["Msg"] = "Booked!";
            return RedirectToAction("Details", "Event", new { id });
        }

        public async Task<IActionResult> MyBookings()
        {
            if (!CurrentUserId.HasValue) return RedirectToAction("Login", "Account");

            var list = await _db.Bookings
                .Include(b => b.Event)
                .Where(b => b.UserId == CurrentUserId.Value)
                .OrderBy(b => b.Event!.Date)
                .ToListAsync();

            return View(list);
        }
    }
}