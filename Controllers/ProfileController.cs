using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GetSocial.Data;
using GetSocial.Models;

namespace GetSocial.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? id)
        {
            var sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (sessionUserId == null) return RedirectToAction("Login", "Account");

            var userId = id ?? sessionUserId.Value;

            var user = await _context.Users
                .Include(u => u.Posts)
                .Include(u => u.Followers)
                .Include(u => u.Following)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return NotFound();

            var posts = await _context.Posts
                .Where(p => p.UserId == userId)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            ViewBag.CurrentUserId = sessionUserId;
            ViewBag.IsOwnProfile = userId == sessionUserId;
            ViewBag.PostCount = posts.Count;
            ViewBag.FollowerCount = user.Followers.Count;
            ViewBag.FollowingCount = user.Following.Count;

            var isFollowing = await _context.Follows
                .AnyAsync(f => f.FollowerId == sessionUserId && f.FollowingId == userId);
            ViewBag.IsFollowing = isFollowing;

            return View((user, posts));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string fullName, string bio, string location)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.FullName = fullName;
                user.Bio = bio;
                user.Location = location;
                await _context.SaveChangesAsync();
                HttpContext.Session.SetString("FullName", fullName);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Follow(int targetId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");
            if (userId.Value == targetId) return RedirectToAction("Index", new { id = targetId });

            try
            {
                var existing = await _context.Follows
                    .FirstOrDefaultAsync(f => f.FollowerId == userId.Value && f.FollowingId == targetId);

                if (existing != null)
                {
                    _context.Follows.Remove(existing);
                }
                else
                {
                    var follow = new Follow
                    {
                        FollowerId = userId.Value,
                        FollowingId = targetId,
                        FollowedAt = DateTime.Now
                    };
                    await _context.Follows.AddAsync(follow);
                }

                await _context.SaveChangesAsync();
            }
            catch
            {
                // Hata olsa bile profile dön
            }

            return RedirectToAction("Index", new { id = targetId });
        }
    }
}