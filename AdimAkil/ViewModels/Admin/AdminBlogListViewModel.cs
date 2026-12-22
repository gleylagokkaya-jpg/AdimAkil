namespace AdimAkil.ViewModels
{
    public class AdminBlogListViewModel
    {
        public string? Q { get; set; }
        public List<BlogCardViewModel> Posts { get; set; } = new();
        public int TotalViews { get; set; }
        public int TotalLikes { get; set; }
        public int TotalComments { get; set; }
    }
}
