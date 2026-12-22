namespace AdimAkil.ViewModels
{
    public class CarListViewModel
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

        public string? City { get; set; }
        public string? Sort { get; set; }
        public string? Q { get; set; }

        public bool HasDates => PickupDate.HasValue && ReturnDate.HasValue && ReturnDate > PickupDate;

        public string Title { get; set; } = "Tüm Araçlar";
        public bool CaravanMode { get; set; }
        public CarGridViewModel Grid { get; set; } = new();
        public List<BrandViewModel> Brands { get; set; } = new();
        public List<CategoryViewModel> Categories { get; set; } = new();
        public List<string> Cities { get; set; } = new();
        public string? PickupLocationName { get; set; }
        public string? ReturnLocationName { get; set; }
        public int Days { get; set; }
    }
}
