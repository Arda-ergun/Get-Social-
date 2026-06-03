using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GetSocial.Data;

namespace GetSocial.Controllers
{
    public class ExploreController : Controller
    {
        private readonly AppDbContext _context;

        public ExploreController(AppDbContext context)
        {
            _context = context;
        }

        // KEŞFET — tüm kullanıcılar ve popüler postlar
        public async Task<IActionResult> Index(string? search)
        {
            var sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (sessionUserId == null) return RedirectToAction("Login", "Account");

            var usersQuery = _context.Users
                .Include(u => u.Posts)
                .Include(u => u.Followers)
                .Where(u => u.Id != sessionUserId);

            if (!string.IsNullOrWhiteSpace(search))
                usersQuery = usersQuery.Where(u =>
                    u.FullName.Contains(search) || u.Username.Contains(search));

            var users = await usersQuery.ToListAsync();

            var popularPosts = await _context.Posts
                .Include(p => p.User)
                .OrderByDescending(p => p.LikeCount)
                .Take(10)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.PopularPosts = popularPosts;
            ViewBag.CurrentUserId = sessionUserId;

            return View(users);
        }
    }
}
