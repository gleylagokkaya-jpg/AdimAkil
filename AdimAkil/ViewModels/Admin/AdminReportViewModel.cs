using AdimAkil.Models;

namespace AdimAkil.ViewModels
{
    public class AdminReportViewModel
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int? LocationId { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public ReservationStatus? Status { get; set; }
        public bool IncludeCancelled { get; set; }

        public List<LocationViewModel> Locations { get; set; } = new();
        public List<CategoryViewModel> Categories { get; set; } = new();
        public List<BrandViewModel> Brands { get; set; } = new();

        public int ReservationCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalDays { get; set; }
        public decimal AverageRevenue { get; set; }
        public double AverageDays { get; set; }
        public int CustomerCount { get; set; }
        public int CancelledCount { get; set; }

        public double OccupancyRate { get; set; }

        public List<(string Label, int Count, int Days, decimal Revenue)> ByLocation { get; set; } = new();
        public List<(string Label, int Count, int Days, decimal Revenue)> ByCategory { get; set; } = new();
        public List<(string Label, int Count, int Days, decimal Revenue)> ByBrand { get; set; } = new();
        public List<(string Label, int Count, int Days, decimal Revenue)> ByMonth { get; set; } = new();
        public List<(string Label, int Count, int Days, decimal Revenue)> ByStatus { get; set; } = new();
        public List<(string Label, int Count, int Days, decimal Revenue)> TopCars { get; set; } = new();

        public List<ReservationCardViewModel> Rows { get; set; } = new();
    }
}
