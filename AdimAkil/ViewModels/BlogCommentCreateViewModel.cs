using System.ComponentModel.DataAnnotations;

namespace AdimAkil.ViewModels
{
    public class BlogCommentCreateViewModel
    {
        public int BlogPostId { get; set; }

        public int? ParentId { get; set; }

        [Display(Name = "Yorumunuz")]
        [Required(ErrorMessage = "Yorumunuzu yazınız!")]
        [StringLength(1000, MinimumLength = 3, ErrorMessage = "Yorum 3 - 1000 karakter olmalıdır!")]
        public string Content { get; set; } = string.Empty;

        public bool IsAuthenticated { get; set; }
        public string? UserFullName { get; set; }
    }
}
