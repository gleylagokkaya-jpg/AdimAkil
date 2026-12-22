using AdimAkil.Models;

namespace AdimAkil.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int CarCount { get; set; }
        public int ActiveCarCount { get; set; }
        public int CaravanCount { get; set; }
        public int BrandCount { get; set; }
        public int LocationCount { get; set; }
        public int UserCount { get; set; }
        public int ReservationCount { get; set; }
        public int PendingCount { get; set; }
        public int ActiveRentalCount { get; set; }
        public int UnreadMessageCount { get; set; }
        public int CommentCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal MonthRevenue { get; set; }

        public int InOfficeCount { get; set; }
        public int OverdueCount { get; set; }

        public List<ReservationCardViewModel> LatestReservations { get; set; } = new();
        public List<CarStatusViewModel> OverdueCars { get; set; } = new();
        public List<ReservationCardViewModel> TodayPickups { get; set; } = new();
        public List<ReservationCardViewModel> TodayReturns { get; set; } = new();
        public Dictionary<ReservationStatus, int> StatusCounts { get; set; } = new();
        public List<(string Name, int Count)> TopCars { get; set; } = new();
        public List<(string City, int Count)> TopCities { get; set; } = new();
    }
}
