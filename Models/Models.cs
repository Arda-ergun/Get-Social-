using System.ComponentModel.DataAnnotations;

namespace GetSocial.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required][StringLength(50)]
        public string Username { get; set; } = "";
        [Required][StringLength(100)]
        public string FullName { get; set; } = "";
        [Required][EmailAddress]
        public string Email { get; set; } = "";
        [Required]
        public string Password { get; set; } = "";
        public string Bio { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime JoinedAt { get; set; } = DateTime.Now;
        public bool IsAdmin { get; set; } = false;

        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<Follow> Followers { get; set; } = new List<Follow>();
        public ICollection<Follow> Following { get; set; } = new List<Follow>();
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();
        public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
    }

    public class Post
    {
        public int Id { get; set; }
        [Required][StringLength(280)]
        public string Content { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int LikeCount { get; set; } = 0;
        public int RepostCount { get; set; } = 0;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Like> Likes { get; set; } = new List<Like>();
    }

    public class Comment
    {
        public int Id { get; set; }
        [Required][StringLength(280)]
        public string Content { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int PostId { get; set; }
        public Post Post { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }

    public class Follow
    {
        public int Id { get; set; }
        public int FollowerId { get; set; }
        public User Follower { get; set; } = null!;
        public int FollowingId { get; set; }
        public User FollowingUser { get; set; } = null!;
        public DateTime FollowedAt { get; set; } = DateTime.Now;
    }

    public class Like
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int PostId { get; set; }
        public Post Post { get; set; } = null!;
        public DateTime LikedAt { get; set; } = DateTime.Now;
    }

    public class Message
    {
        public int Id { get; set; }
        [Required]
        public string Content { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
        public int SenderId { get; set; }
        public User Sender { get; set; } = null!;
        public int ReceiverId { get; set; }
        public User Receiver { get; set; } = null!;
    }
}
