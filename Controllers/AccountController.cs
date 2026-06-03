using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GetSocial.Data;
using GetSocial.Models;

namespace GetSocial.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // LOGIN GET
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // LOGIN POST
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("FullName", user.FullName);
                HttpContext.Session.SetString("IsAdmin", user.IsAdmin ? "true" : "false");
                if (user.IsAdmin)
                    return RedirectToAction("Index", "Dashboard");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        // REGISTER GET
        public IActionResult Register()
        {
            return RedirectToAction("Login");
        }

        // REGISTER POST
        [HttpPost]
        public async Task<IActionResult> Register(string fullName, string username, string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match!";
                return RedirectToAction("Login");
            }

            var exists = await _context.Users.AnyAsync(u => u.Email == email || u.Username == username);
            if (exists)
            {
                ViewBag.Error = "Email or username already taken!";
                return RedirectToAction("Login");
            }

            var user = new User
            {
                FullName = fullName,
                Username = username,
                Email = email,
                Password = password,
                Bio = "",
                Location = "",
                JoinedAt = DateTime.Now,
                IsAdmin = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetString("IsAdmin", "false");

            return RedirectToAction("Index", "Home");
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}