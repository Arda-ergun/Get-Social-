using Microsoft.EntityFrameworkCore;
using GetSocial.Models;

namespace GetSocial.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Follow> Follows { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Like> Likes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Follow>()
                .HasOne(f => f.Follower)
                .WithMany(u => u.Following)
                .HasForeignKey(f => f.FollowerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Follow>()
                .HasOne(f => f.FollowingUser)
                .WithMany(u => u.Followers)
                .HasForeignKey(f => f.FollowingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "ahmetyilmaz", FullName = "Ahmet Yılmaz", Email = "ahmet@getsocial.com", Password = "123456", Bio = "Futbol tutkunu ⚽", Location = "İstanbul", JoinedAt = DateTime.Parse("2024-01-15") },
                new User { Id = 2, Username = "aysekaya", FullName = "Ayşe Kaya", Email = "ayse@getsocial.com", Password = "123456", Bio = "Voleybol oyuncusu 🏐", Location = "Ankara", JoinedAt = DateTime.Parse("2024-02-10") },
                new User { Id = 3, Username = "mehmetd", FullName = "Mehmet Demir", Email = "mehmet@getsocial.com", Password = "123456", Bio = "Basketbol ve fitness 🏀", Location = "İzmir", JoinedAt = DateTime.Parse("2024-03-05") },
                new User { Id = 4, Username = "efesahin", FullName = "Efe Şahin", Email = "efe@getsocial.com", Password = "123456", Bio = "Koşu ve bisiklet 🚴", Location = "Bursa", JoinedAt = DateTime.Parse("2024-04-01") },
                new User { Id = 5, Username = "admin", FullName = "Admin", Email = "admin@getsocial.com", Password = "admin123", Bio = "Site yöneticisi", Location = "İstanbul", JoinedAt = DateTime.Parse("2024-01-01"), IsAdmin = true }
            );

            modelBuilder.Entity<Post>().HasData(
                new Post { Id = 1, Content = "Bugün sabah 10 km koştum, kendimi çok iyi hissediyorum! 🏃‍♂️ #Koşu #Spor", CreatedAt = DateTime.Parse("2024-06-01 07:00"), LikeCount = 34, RepostCount = 8, UserId = 1 },
                new Post { Id = 2, Content = "Voleybol maçında takımımız 3-1 galip geldi! Muhteşem bir gece 🏐🔥 #Voleybol", CreatedAt = DateTime.Parse("2024-06-01 20:00"), LikeCount = 58, RepostCount = 15, UserId = 2 },
                new Post { Id = 3, Content = "Basketbol antrenmanı bitti. 3 sayılık atışlar üzerinde çok çalıştık bugün 🏀 #Basketbol", CreatedAt = DateTime.Parse("2024-06-01 18:00"), LikeCount = 72, RepostCount = 11, UserId = 3 },
                new Post { Id = 4, Content = "Galatasaray - Fenerbahçe derbisi için sabırsızlanıyorum! Kim kazanır? ⚽🔥 #Derbi", CreatedAt = DateTime.Parse("2024-06-01 12:00"), LikeCount = 120, RepostCount = 45, UserId = 1 },
                new Post { Id = 5, Content = "Bugün 50 km bisiklet sürdüm! Boğaz manzarasıyla harika bir antrenman 🚴‍♀️ #Bisiklet", CreatedAt = DateTime.Parse("2024-06-01 16:00"), LikeCount = 89, RepostCount = 22, UserId = 4 },
                new Post { Id = 6, Content = "Spor salonunda yeni kişisel rekorumu kırdım! Bench press 100 kg 💪 #Fitness #Gym", CreatedAt = DateTime.Parse("2024-06-01 09:00"), LikeCount = 44, RepostCount = 7, UserId = 2 },
                new Post { Id = 7, Content = "Milli takımımız yarın sahaya çıkıyor! Hepinizi maça davet ediyorum 🇹🇷⚽ #MilliTakım", CreatedAt = DateTime.Parse("2024-06-01 14:00"), LikeCount = 201, RepostCount = 67, UserId = 3 },
                new Post { Id = 8, Content = "Sabah yogası ile güne başlamak başka bir güzellik 🧘‍♀️ Herkese enerjik bir gün! #Yoga #Spor", CreatedAt = DateTime.Parse("2024-06-01 06:30"), LikeCount = 55, RepostCount = 13, UserId = 4 }
            );

            modelBuilder.Entity<Follow>().HasData(
                new Follow { Id = 1, FollowerId = 1, FollowingId = 2, FollowedAt = DateTime.Parse("2024-06-01") },
                new Follow { Id = 2, FollowerId = 1, FollowingId = 3, FollowedAt = DateTime.Parse("2024-06-01") },
                new Follow { Id = 3, FollowerId = 2, FollowingId = 1, FollowedAt = DateTime.Parse("2024-06-01") },
                new Follow { Id = 4, FollowerId = 3, FollowingId = 4, FollowedAt = DateTime.Parse("2024-06-01") },
                new Follow { Id = 5, FollowerId = 4, FollowingId = 1, FollowedAt = DateTime.Parse("2024-06-01") }
            );

            modelBuilder.Entity<Message>().HasData(
                new Message { Id = 1, Content = "Bugünkü maçı izledin mi? İnanılmazdı! ⚽", SentAt = DateTime.Parse("2024-06-01 21:00"), IsRead = true, SenderId = 1, ReceiverId = 2 },
                new Message { Id = 2, Content = "Evet izledim, harika bir maçtı! 🔥", SentAt = DateTime.Parse("2024-06-01 21:05"), IsRead = true, SenderId = 2, ReceiverId = 1 },
                new Message { Id = 3, Content = "Yarın antrenman var mı?", SentAt = DateTime.Parse("2024-06-01 21:10"), IsRead = false, SenderId = 1, ReceiverId = 3 }
            );
        }
    }
}
