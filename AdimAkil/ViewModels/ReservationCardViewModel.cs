using AdimAkil.Models;

namespace AdimAkil.ViewModels
{
    public class ReservationCardViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public ReservationStatus Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public string StatusBadge { get; set; } = "secondary";

        public int CarId { get; set; }
        public string CarFullName { get; set; } = string.Empty;
        public string CarPlate { get; set; } = string.Empty;
        public string CarColor { get; set; } = string.Empty;
        public string CarColorHex { get; set; } = "#e5e7eb";
        public string CarTransmission { get; set; } = string.Empty;
        public string CarFuelType { get; set; } = string.Empty;
        public CarVisualViewModel CarVisual { get; set; } = new();

        public int PickupLocationId { get; set; }
        public string PickupLocationName { get; set; } = string.Empty;
        public string PickupLocationCity { get; set; } = string.Empty;
        public int ReturnLocationId { get; set; }
        public string ReturnLocationName { get; set; } = string.Empty;
        public string ReturnLocationCity { get; set; } = string.Empty;
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }

        public int DriverAge { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Note { get; set; }
        public string? UserFullName { get; set; }

        public bool AdditionalDriver { get; set; }
        public bool ChildSeat { get; set; }
        public bool FullInsurance { get; set; }
        public int TotalDays { get; set; }
        public decimal DailyPrice { get; set; }
        public decimal ExtrasTotal { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }

        public bool ShowCancel { get; set; } = true;

        public bool CanCancel => ShowCancel
            && (Status == ReservationStatus.Pending || Status == ReservationStatus.Confirmed)
            && PickupDate > DateTime.Now.AddHours(24);
    }
}
