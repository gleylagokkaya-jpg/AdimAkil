using AdimAkil.Models;

namespace AdimAkil.ViewModels
{
    /// <summary>Ana sayfa arama formu ve araç listesi filtreleri için ortak model.</summary>
    public class CarFilterViewModel
    {
        public int? PickupLocationId { get; set; }
        public int? ReturnLocationId { get; set; }
        public DateTime? PickupDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int? DriverAge { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Sort { get; set; }
        public string? Q { get; set; }

        public bool HasDates => PickupDate.HasValue && ReturnDate.HasValue && ReturnDate > PickupDate;
    }

    public class CarListViewModel
    {
        public List<Car> Cars { get; set; } = new();
        public CarFilterViewModel Filter { get; set; } = new();
        public List<Brand> Brands { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Location> Locations { get; set; } = new();
        public string Title { get; set; } = "Tüm Araçlar";
        public bool CaravanMode { get; set; }
    }

    public class CarDetailViewModel
    {
        public Car Car { get; set; } = null!;
        public List<Location> Locations { get; set; } = new();
        public ReservationCreateViewModel Reservation { get; set; } = new();
        public List<Car> SimilarCars { get; set; } = new();
    }

    public class HomeViewModel
    {
        public CarFilterViewModel Filter { get; set; } = new();
        public List<Location> Locations { get; set; } = new();
        public List<Location> PopularLocations { get; set; } = new();
        public List<Brand> Brands { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Car> FeaturedCars { get; set; } = new();
        public List<Car> AllCars { get; set; } = new();
        public List<Car> Caravans { get; set; } = new();
        public List<BlogPost> LatestPosts { get; set; } = new();
        public int CarCount { get; set; }
        public int BrandCount { get; set; }
        public int LocationCount { get; set; }
        public int ReservationCount { get; set; }
    }
}
