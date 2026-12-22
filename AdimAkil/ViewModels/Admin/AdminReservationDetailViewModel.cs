namespace AdimAkil.ViewModels
{
    public class AdminReservationDetailViewModel
    {
        public ReservationCardViewModel Reservation { get; set; } = new();

        public CarStatusViewModel? Car { get; set; }
    }
}
