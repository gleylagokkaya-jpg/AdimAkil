using System.ComponentModel.DataAnnotations;

namespace AdimAkil.Models
{
    public class BlogComment
    {
        public int Id { get; set; }

        public int BlogPostId { get; set; }
        public BlogPost? BlogPost { get; set; }

        public int UserId { get; set; }
        public AppUser? User { get; set; }

        public int? ParentId { get; set; }
        public BlogComment? Parent { get; set; }
        public ICollection<BlogComment> Replies { get; set; } = new List<BlogComment>();

        [Display(Name = "Yorum")]
        [Required(ErrorMessage = "Yorumunuzu yazınız!")]
        [StringLength(1000, MinimumLength = 3)]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Onaylı")]
        public bool IsApproved { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
