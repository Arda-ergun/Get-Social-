using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GetSocial.Data;

namespace GetSocial.Controllers
{
    public class NotificationController : Controller
    {
        private readonly AppDbContext _context;

        public NotificationController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (sessionUserId == null) return RedirectToAction("Login", "Account");

            // Yeni takipçiler
            var newFollowers = await _context.Follows
                .Where(f => f.FollowingId == sessionUserId)
                .Include(f => f.Follower)
                .OrderByDescending(f => f.FollowedAt)
                .ToListAsync();

            // Okunmamış mesajlar
            var unreadMessages = await _context.Messages
                .Where(m => m.ReceiverId == sessionUserId && !m.IsRead)
                .Include(m => m.Sender)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            ViewBag.NewFollowers = newFollowers;
            ViewBag.UnreadMessages = unreadMessages;
            ViewBag.CurrentUserId = sessionUserId;

            return View();
        }
    }
}
