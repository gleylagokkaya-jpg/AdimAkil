using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdimAkil.Models
{
    public class Car
    {
        public int Id { get; set; }

        [Display(Name = "Marka")]
        [Range(1, int.MaxValue, ErrorMessage = "Marka seçiniz!")]
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }

        [Display(Name = "Kategori")]
        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçiniz!")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Display(Name = "Plaka")]
        [Required(ErrorMessage = "Plaka giriniz!")]
        [StringLength(15)]
        public string Plate { get; set; } = string.Empty;

        [Display(Name = "Bulunduğu Lokasyon")]
        public int? CurrentLocationId { get; set; }
        public Location? CurrentLocation { get; set; }

        [Display(Name = "Kilometre")]
        [Range(0, 2000000, ErrorMessage = "Geçerli bir kilometre giriniz!")]
        public int Mileage { get; set; }

        [Display(Name = "Model")]
        [Required(ErrorMessage = "Model adını giriniz!")]
        [StringLength(60)]
        public string Model { get; set; } = string.Empty;

        [Display(Name = "Model Yılı")]
        [Range(2015, 2030, ErrorMessage = "2015 - 2030 arası olmalıdır!")]
        public int Year { get; set; } = DateTime.Now.Year;

        [Display(Name = "Renk")]
        [Required(ErrorMessage = "Renk giriniz!")]
        [StringLength(30)]
        public string Color { get; set; } = string.Empty;

        [Display(Name = "Renk Kodu")]
        [Required(ErrorMessage = "Renk kodunu seçiniz!")]
        [StringLength(7)]
        public string ColorHex { get; set; } = "#e5e7eb";

        [Display(Name = "Kasa Tipi")]
        [Required(ErrorMessage = "Kasa tipini seçiniz!")]
        [StringLength(20)]
        public string BodyType { get; set; } = "Sedan";

        [Display(Name = "Yakıt")]
        [Required(ErrorMessage = "Yakıt tipini seçiniz!")]
        [StringLength(20)]
        public string FuelType { get; set; } = "Benzin";

        [Display(Name = "Vites")]
        [Required(ErrorMessage = "Vites tipini seçiniz!")]
        [StringLength(20)]
        public string Transmission { get; set; } = "Otomatik";

        [Display(Name = "Koltuk")]
        [Range(1, 20, ErrorMessage = "1 - 20 arası olmalıdır!")]
        public int Seats { get; set; } = 5;

        [Display(Name = "Kapı")]
        [Range(2, 6, ErrorMessage = "2 - 6 arası olmalıdır!")]
        public int Doors { get; set; } = 4;

        [Display(Name = "Bavul")]
        [Range(0, 10, ErrorMessage = "0 - 10 arası olmalıdır!")]
        public int Luggage { get; set; } = 2;

        [Display(Name = "Yatak Kapasitesi (karavan)")]
        public int? SleepingCapacity { get; set; }

        [Display(Name = "Motor / Batarya")]
        [StringLength(60)]
        public string? EngineInfo { get; set; }

        [Display(Name = "Tüketim / Menzil")]
        [StringLength(60)]
        public string? Consumption { get; set; }

        [Display(Name = "Günlük Fiyat (₺)")]
        [Range(1, 1000000, ErrorMessage = "Geçerli bir fiyat giriniz!")]
        public decimal DailyPrice { get; set; }

        [Display(Name = "Depozito (₺)")]
        [Range(0, 1000000, ErrorMessage = "Geçerli bir tutar giriniz!")]
        public decimal Deposit { get; set; }

        [Display(Name = "Min. Sürücü Yaşı")]
        [Range(18, 30, ErrorMessage = "18 - 30 arası olmalıdır!")]
        public int MinDriverAge { get; set; } = 21;

        [Display(Name = "Min. Ehliyet Yılı")]
        [Range(0, 10, ErrorMessage = "0 - 10 arası olmalıdır!")]
        public int MinLicenseYears { get; set; } = 1;

        [Display(Name = "Özellikler (virgülle ayırın)")]
        [StringLength(500)]
        public string? Features { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "Görsel URL (opsiyonel)")]
        [StringLength(300)]
        public string? ImageUrl { get; set; }

        [Display(Name = "Öne Çıkan")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

        [NotMapped]
        public string FullName => $"{Brand?.Name} {Model}".Trim();

        [NotMapped]
        public List<string> FeatureList => string.IsNullOrWhiteSpace(Features)
            ? new List<string>()
            : Features.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }
}
