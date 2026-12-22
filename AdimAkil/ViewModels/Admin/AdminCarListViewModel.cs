namespace AdimAkil.ViewModels
{
    public class AdminCarListViewModel
    {
        public string? Q { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public int? LocationId { get; set; }
        public string? Status { get; set; }
        public string? Sort { get; set; }

        public List<CarStatusViewModel> Cars { get; set; } = new();
        public List<BrandViewModel> Brands { get; set; } = new();
        public List<CategoryViewModel> Categories { get; set; } = new();
        public List<LocationViewModel> Locations { get; set; } = new();

        public int TotalCount { get; set; }
        public int InOfficeCount { get; set; }
        public int RentedCount { get; set; }
        public int OverdueCount { get; set; }
        public int PassiveCount { get; set; }
    }
}
