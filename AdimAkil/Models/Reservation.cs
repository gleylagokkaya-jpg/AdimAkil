using System.ComponentModel.DataAnnotations;

namespace AdimAkil.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Display(Name = "Rezervasyon Kodu")]
        [StringLength(12)]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Araç")]
        public int CarId { get; set; }
        public Car? Car { get; set; }

        [Display(Name = "Alış Yeri")]
        public int PickupLocationId { get; set; }
        public Location? PickupLocation { get; set; }

        [Display(Name = "Dönüş Yeri")]
        public int ReturnLocationId { get; set; }
        public Location? ReturnLocation { get; set; }

        public int? UserId { get; set; }
        public AppUser? User { get; set; }

        [Display(Name = "Alış Tarihi")]
        public DateTime PickupDate { get; set; }

        [Display(Name = "Dönüş Tarihi")]
        public DateTime ReturnDate { get; set; }

        [Display(Name = "Sürücü Yaşı")]
        public int DriverAge { get; set; }

        [Display(Name = "Ad Soyad")]
        [StringLength(60)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Not")]
        [StringLength(500)]
        public string? Note { get; set; }

        [Display(Name = "Ek Sürücü")]
        public bool AdditionalDriver { get; set; }

        [Display(Name = "Çocuk Koltuğu")]
        public bool ChildSeat { get; set; }

        [Display(Name = "Tam Kasko")]
        public bool FullInsurance { get; set; }

        [Display(Name = "Gün")]
        public int TotalDays { get; set; }

        [Display(Name = "Günlük Fiyat")]
        public decimal DailyPrice { get; set; }

        [Display(Name = "Ek Hizmetler")]
        public decimal ExtrasTotal { get; set; }

        [Display(Name = "Toplam Tutar")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "Durum")]
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        [Display(Name = "Oluşturulma")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
