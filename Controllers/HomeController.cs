using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GetSocial.Data;
using GetSocial.Models;

namespace GetSocial.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var posts = await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var likedPostIds = await _context.Likes
                .Where(l => l.UserId == userId)
                .Select(l => l.PostId)
                .ToListAsync();

            var currentUser = await _context.Users.FindAsync(userId);
            ViewBag.CurrentUser = currentUser;
            ViewBag.UserId = userId;
            ViewBag.DebugSession = HttpContext.Session.GetInt32("UserId");

            return View((posts, likedPostIds));
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(string content)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (!string.IsNullOrWhiteSpace(content) && content.Length <= 280)
            {
                var post = new Post
                {
                    Content = content,
                    UserId = userId.Value,
                    CreatedAt = DateTime.Now
                };
                _context.Posts.Add(post);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeletePost(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var post = await _context.Posts.FindAsync(id);

            if (post != null && post.UserId == userId)
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Like(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var post = await _context.Posts.FindAsync(id);
            if (post == null) return RedirectToAction("Index");

            var existing = await _context.Likes
                .FirstOrDefaultAsync(l => l.PostId == id && l.UserId == userId);

            if (existing != null)
            {
                _context.Likes.Remove(existing);
                post.LikeCount = Math.Max(0, post.LikeCount - 1);
            }
            else
            {
                _context.Likes.Add(new GetSocial.Models.Like
                {
                    PostId = id,
                    UserId = userId.Value,
                    LikedAt = DateTime.Now
                });
                post.LikeCount++;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}