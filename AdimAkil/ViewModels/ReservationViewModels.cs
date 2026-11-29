using System.ComponentModel.DataAnnotations;
using AdimAkil.Models;

namespace AdimAkil.ViewModels
{
    public class ReservationCreateViewModel
    {
        public int CarId { get; set; }

        [Display(Name = "Alış Yeri")]
        [Range(1, int.MaxValue, ErrorMessage = "Alış yerini seçiniz!")]
        public int PickupLocationId { get; set; }

        [Display(Name = "Dönüş Yeri")]
        [Range(1, int.MaxValue, ErrorMessage = "Dönüş yerini seçiniz!")]
        public int ReturnLocationId { get; set; }

        [Display(Name = "Alış Tarihi")]
        [Required(ErrorMessage = "Alış tarihini seçiniz!")]
        public DateTime PickupDate { get; set; } = DateTime.Today.AddDays(1).AddHours(10);

        [Display(Name = "Dönüş Tarihi")]
        [Required(ErrorMessage = "Dönüş tarihini seçiniz!")]
        public DateTime ReturnDate { get; set; } = DateTime.Today.AddDays(4).AddHours(10);

        [Display(Name = "Sürücü Yaşı")]
        [Range(18, 85, ErrorMessage = "Sürücü yaşı 18 - 85 arası olmalıdır!")]
        public int DriverAge { get; set; } = 30;

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        [StringLength(60)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [Required(ErrorMessage = "Telefon giriniz!")]
        [Phone(ErrorMessage = "Geçerli bir telefon giriniz!")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Notunuz")]
        [StringLength(500)]
        public string? Note { get; set; }

        [Display(Name = "Ek Sürücü")]
        public bool AdditionalDriver { get; set; }

        [Display(Name = "Çocuk Koltuğu")]
        public bool ChildSeat { get; set; }

        [Display(Name = "Tam Kasko")]
        public bool FullInsurance { get; set; }

        [Display(Name = "Kiralama koşullarını okudum, kabul ediyorum")]
        public bool AcceptTerms { get; set; }
    }

    public class ReservationLookupViewModel
    {
        [Display(Name = "Rezervasyon Kodu")]
        [Required(ErrorMessage = "Rezervasyon kodunu giriniz!")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; } = string.Empty;
    }

    public class DashboardViewModel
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
        public decimal TotalRevenue { get; set; }
        public decimal MonthRevenue { get; set; }
        public List<Reservation> LatestReservations { get; set; } = new();
        public Dictionary<ReservationStatus, int> StatusCounts { get; set; } = new();
        public List<(string Name, int Count)> TopCars { get; set; } = new();
        public List<(string City, int Count)> TopCities { get; set; } = new();
    }
}
