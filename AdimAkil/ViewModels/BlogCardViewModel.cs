namespace AdimAkil.ViewModels
{
    public class BlogCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string? Tag { get; set; }
        public string? CoverEmoji { get; set; }
        public string? ImageUrl { get; set; }
        public string Author { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsPublished { get; set; }
        public int ViewCount { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public int ReadingMinutes { get; set; }

        public string Size { get; set; } = "normal";
    }
}
