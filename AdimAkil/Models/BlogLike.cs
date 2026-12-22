namespace AdimAkil.Models
{
    public class BlogLike
    {
        public int Id { get; set; }

        public int BlogPostId { get; set; }
        public BlogPost? BlogPost { get; set; }

        public int UserId { get; set; }
        public AppUser? User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
