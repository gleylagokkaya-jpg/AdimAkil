using AdimAkil.Models;

namespace AdimAkil.ViewModels
{
    public class AdminReservationListViewModel
    {
        public ReservationStatus? Status { get; set; }
        public string? Q { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int? LocationId { get; set; }
        public int? CarId { get; set; }
        public string? Sort { get; set; }

        public List<ReservationCardViewModel> Reservations { get; set; } = new();
        public List<LocationViewModel> Locations { get; set; } = new();
        public Dictionary<ReservationStatus, int> Counts { get; set; } = new();
        public decimal FilteredTotal { get; set; }
        public string? CarPlate { get; set; }
    }
}
