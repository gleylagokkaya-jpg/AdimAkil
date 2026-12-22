namespace AdimAkil.ViewModels
{
    public class CarCardViewModel
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryIcon { get; set; }
        public string? CategorySlug { get; set; }
        public string Model { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
        public string ColorHex { get; set; } = "#e5e7eb";
        public string FuelType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public int Seats { get; set; }
        public int Luggage { get; set; }
        public int? SleepingCapacity { get; set; }
        public decimal DailyPrice { get; set; }
        public int MinDriverAge { get; set; }
        public int MinLicenseYears { get; set; }
        public bool IsFeatured { get; set; }

        public string? LocationName { get; set; }
        public string? LocationCity { get; set; }

        public CarVisualViewModel Visual { get; set; } = new();

        public string DetailQuery { get; set; } = string.Empty;
    }
}
