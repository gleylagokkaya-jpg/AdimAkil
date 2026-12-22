namespace AdimAkil.ViewModels
{
    public class AdminBrandListViewModel
    {
        public string? Q { get; set; }
        public List<BrandViewModel> Brands { get; set; } = new();
    }
}
