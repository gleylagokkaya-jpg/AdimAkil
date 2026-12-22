namespace AdimAkil.ViewModels
{
    public class MyReservationsViewModel
    {
        public string FullName { get; set; } = string.Empty;

        public string Filter { get; set; } = "all";

        public List<ReservationCardViewModel> Reservations { get; set; } = new();

        public int AllCount { get; set; }
        public int UpcomingCount { get; set; }
        public int ActiveCount { get; set; }
        public int PastCount { get; set; }
        public int CancelledCount { get; set; }
        public decimal TotalSpent { get; set; }
    }
}
