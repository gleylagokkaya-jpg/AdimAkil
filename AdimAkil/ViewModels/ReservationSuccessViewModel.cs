namespace AdimAkil.ViewModels
{
    public class ReservationSuccessViewModel
    {
        public string Code { get; set; } = string.Empty;
        public ReservationCardViewModel Reservation { get; set; } = new();
        public bool IsAuthenticated { get; set; }
    }
}
