namespace AdimAkil.ViewModels
{
    public class BlogDetailViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Tag { get; set; }
        public string? CoverEmoji { get; set; }
        public string? ImageUrl { get; set; }
        public string Author { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int ViewCount { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public int ReadingMinutes { get; set; }

        public bool IsLiked { get; set; }
        public bool IsAuthenticated { get; set; }
        public string ShareUrl { get; set; } = string.Empty;

        public List<BlogCommentViewModel> Comments { get; set; } = new();
        public BlogCommentCreateViewModel NewComment { get; set; } = new();
        public List<BlogCardViewModel> Related { get; set; } = new();
    }
}
