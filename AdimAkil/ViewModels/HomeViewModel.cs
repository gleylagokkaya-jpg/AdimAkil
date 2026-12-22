namespace AdimAkil.ViewModels
{
    public class HomeViewModel
    {
        public DateTime PickupDate { get; set; } = DateTime.Today.AddDays(1).AddHours(10);
        public DateTime ReturnDate { get; set; } = DateTime.Today.AddDays(4).AddHours(10);
        public int DriverAge { get; set; } = 30;

        public LocationOptionsViewModel LocationOptions { get; set; } = new();
        public List<LocationViewModel> PopularLocations { get; set; } = new();
        public List<BrandViewModel> Brands { get; set; } = new();
        public List<CategoryViewModel> Categories { get; set; } = new();
        public List<CarCardViewModel> FeaturedCars { get; set; } = new();
        public List<CarCardViewModel> AllCars { get; set; } = new();
        public List<CarCardViewModel> Caravans { get; set; } = new();
        public List<BlogCardViewModel> LatestPosts { get; set; } = new();

        public int CarCount { get; set; }
        public int BrandCount { get; set; }
        public int LocationCount { get; set; }
        public int ReservationCount { get; set; }
    }
}
