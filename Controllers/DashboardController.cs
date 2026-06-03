using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GetSocial.Data;

namespace GetSocial.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // DASHBOARD — istatistikler ve kullanıcı yönetimi
        public async Task<IActionResult> Index()
        {
            var sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (sessionUserId == null) return RedirectToAction("Login", "Account");

            // Sadece admin görebilir
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "true") return RedirectToAction("Index", "Home");

            var users = await _context.Users
                .Include(u => u.Posts)
                .Include(u => u.Followers)
                .ToListAsync();

            var posts = await _context.Posts
                .Include(p => p.User)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            ViewBag.TotalUsers = users.Count;
            ViewBag.TotalPosts = posts.Count;
            ViewBag.TotalLikes = posts.Sum(p => p.LikeCount);
            ViewBag.TotalFollows = await _context.Follows.CountAsync();
            ViewBag.Posts = posts;
            ViewBag.CurrentUserId = sessionUserId;

            return View(users);
        }

        // KULLANICI SİL
        public async Task<IActionResult> DeleteUser(int id)
        {
            var sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (sessionUserId == null) return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user != null && user.Id != sessionUserId)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
