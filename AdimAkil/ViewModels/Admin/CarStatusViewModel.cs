using AdimAkil.Services;

namespace AdimAkil.ViewModels
{
    public class CarStatusViewModel
    {
        public int Id { get; set; }
        public string Plate { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryIcon { get; set; }
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
        public string ColorHex { get; set; } = "#e5e7eb";
        public string FuelType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public int Seats { get; set; }
        public int Mileage { get; set; }
        public decimal DailyPrice { get; set; }
        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }
        public CarVisualViewModel Visual { get; set; } = new();

        public int? LocationId { get; set; }
        public string? LocationName { get; set; }
        public string? LocationCity { get; set; }
        public string? LocationCode { get; set; }
        public string? LocationAddress { get; set; }
        public string? LocationPhone { get; set; }

        public CarState State { get; set; }
        public string StateText => State.ToText();
        public string StateBadge => State.ToBadge();
        public string StateIcon => State.ToIcon();

        public ReservationCardViewModel? ActiveRental { get; set; }
        public ReservationCardViewModel? NextReservation { get; set; }
        public List<ReservationCardViewModel> History { get; set; } = new();

        public string WhereText => State switch
        {
            CarState.Rented => $"Müşteride ({ActiveRental?.FullName}) · {ActiveRental?.ReturnDate:dd.MM.yyyy HH:mm} tarihinde {ActiveRental?.ReturnLocationName} noktasına dönecek",
            CarState.Overdue => $"Müşteride ({ActiveRental?.FullName}) · İADE GECİKTİ! {ActiveRental?.ReturnDate:dd.MM.yyyy HH:mm} tarihinde {ActiveRental?.ReturnLocationName} noktasına dönmeliydi",
            CarState.Passive => LocationName == null ? "Pasif (lokasyon atanmamış)" : $"Pasif · {LocationName} ({LocationCity})",
            _ => LocationName == null ? "Lokasyon atanmamış" : $"{LocationName} ({LocationCity}) otoparkında"
        };
    }
}
