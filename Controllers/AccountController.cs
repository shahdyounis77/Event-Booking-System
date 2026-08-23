using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectEventBooking.Data;
using ProjectEventBooking.Models;

namespace ProjectEventBooking.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(User model)
        {
            if (!ModelState.IsValid) return View(model);

            bool exists = await _db.Users.AnyAsync(u => u.UserName == model.UserName);
            if (exists)
            {
                ModelState.AddModelError("", "Username already exists.");
                return View(model);
            }

            _db.Users.Add(model);
            await _db.SaveChangesAsync();

            TempData["Msg"] = "Registered! Please login.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string userName, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password);
            if (user == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.UserName);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}