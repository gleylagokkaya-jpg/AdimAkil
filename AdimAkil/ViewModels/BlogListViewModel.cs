namespace AdimAkil.ViewModels
{
    public class BlogListViewModel
    {
        public string? Q { get; set; }
        public string? Tag { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;

        public List<BlogCardViewModel> Posts { get; set; } = new();
        public List<string> Tags { get; set; } = new();
        public List<BlogCardViewModel> PopularPosts { get; set; } = new();
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }
}
