namespace AdimAkil.ViewModels
{
    public class BlogCommentViewModel
    {
        public int Id { get; set; }
        public int BlogPostId { get; set; }
        public string PostTitle { get; set; } = string.Empty;
        public string PostSlug { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public int UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }

        public bool CanDelete { get; set; }

        public bool CanReply { get; set; }

        public List<BlogCommentViewModel> Replies { get; set; } = new();

        public string Initial => string.IsNullOrWhiteSpace(UserFullName) ? "?" : UserFullName.Trim()[..1].ToUpper();
    }
}
