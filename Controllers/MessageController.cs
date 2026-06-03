using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GetSocial.Data;
using GetSocial.Models;

namespace GetSocial.Controllers
{
    public class MessageController : Controller
    {
        private readonly AppDbContext _context;

        public MessageController(AppDbContext context)
        {
            _context = context;
        }

        // MESAJ KUTUSU — sol: kullanıcı listesi, sağ: konuşma
        [Route("Message/Index")]
        public async Task<IActionResult> Index(int? userId)
        {
            var sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (sessionUserId == null) return RedirectToAction("Login", "Account");

            // Mesajlaştığı kullanıcılar
            var contacts = await _context.Messages
                .Where(m => m.SenderId == sessionUserId || m.ReceiverId == sessionUserId)
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .ToListAsync();

            var contactUsers = contacts
                .Select(m => m.SenderId == sessionUserId ? m.Receiver : m.Sender)
                .DistinctBy(u => u.Id)
                .ToList();

            // Seçili kullanıcıyla konuşma
            List<Message> conversation = new();
            User? selectedUser = null;

            if (userId.HasValue)
            {
                selectedUser = await _context.Users.FindAsync(userId.Value);
                conversation = await _context.Messages
                    .Where(m =>
                        (m.SenderId == sessionUserId && m.ReceiverId == userId) ||
                        (m.SenderId == userId && m.ReceiverId == sessionUserId))
                    .Include(m => m.Sender)
                    .Include(m => m.Receiver)
                    .OrderBy(m => m.SentAt)
                    .ToListAsync();

                // Okunmamış mesajları okundu yap
                var unread = conversation.Where(m => m.ReceiverId == sessionUserId && !m.IsRead).ToList();
                unread.ForEach(m => m.IsRead = true);
                await _context.SaveChangesAsync();

                // Kişi listedeyse ekle
                if (selectedUser != null && !contactUsers.Any(u => u.Id == selectedUser.Id))
                    contactUsers.Insert(0, selectedUser);
            }

            // Tüm kullanıcılar (yeni mesaj için)
            var allUsers = await _context.Users
                .Where(u => u.Id != sessionUserId)
                .ToListAsync();

            ViewBag.CurrentUserId = sessionUserId;
            ViewBag.ContactUsers = contactUsers;
            ViewBag.SelectedUser = selectedUser;
            ViewBag.Conversation = conversation;
            ViewBag.AllUsers = allUsers;

            // Okunmamış sayısı
            ViewBag.UnreadCount = await _context.Messages
                .CountAsync(m => m.ReceiverId == sessionUserId && !m.IsRead);

            return View();
        }

        // MESAJ GÖNDER
        [HttpPost]
        public async Task<IActionResult> Send(int receiverId, string content)
        {
            var sessionUserId = HttpContext.Session.GetInt32("UserId");
            if (sessionUserId == null) return RedirectToAction("Login", "Account");

            if (!string.IsNullOrWhiteSpace(content))
            {
                var message = new Message
                {
                    Content = content,
                    SenderId = sessionUserId.Value,
                    ReceiverId = receiverId,
                    SentAt = DateTime.Now,
                    IsRead = false
                };
                _context.Messages.Add(message);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", new { userId = receiverId });
        }
    }
}
