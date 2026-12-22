namespace AdimAkil.ViewModels
{
    public class CarDetailViewModel
    {
        public int Id { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string? BrandCountry { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryIcon { get; set; }
        public string? CategorySlug { get; set; }
        public string Model { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
        public string ColorHex { get; set; } = "#e5e7eb";
        public string BodyType { get; set; } = string.Empty;
        public string FuelType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public int Seats { get; set; }
        public int Doors { get; set; }
        public int Luggage { get; set; }
        public int? SleepingCapacity { get; set; }
        public string? EngineInfo { get; set; }
        public string? Consumption { get; set; }
        public decimal DailyPrice { get; set; }
        public decimal Deposit { get; set; }
        public int MinDriverAge { get; set; }
        public int MinLicenseYears { get; set; }
        public string? Description { get; set; }
        public List<string> FeatureList { get; set; } = new();
        public string? LocationName { get; set; }
        public string? LocationCity { get; set; }
        public CarVisualViewModel Visual { get; set; } = new();

        public bool IsCaravan => CategorySlug == "karavan";

        public ReservationCreateViewModel Reservation { get; set; } = new();
        public List<CarCardViewModel> SimilarCars { get; set; } = new();
    }
}
