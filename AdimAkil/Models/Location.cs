using System.ComponentModel.DataAnnotations;

namespace AdimAkil.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Display(Name = "Lokasyon Adı")]
        [Required(ErrorMessage = "Lokasyon adını giriniz!")]
        [StringLength(80)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "İl")]
        [Required(ErrorMessage = "İl giriniz!")]
        [StringLength(40)]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Tip")]
        [Required(ErrorMessage = "Tip seçiniz!")]
        [StringLength(20)]
        public string Type { get; set; } = "Şehir Ofisi";

        [Display(Name = "Kod")]
        [StringLength(5)]
        public string? Code { get; set; }

        [Display(Name = "Adres")]
        [StringLength(200)]
        public string? Address { get; set; }

        [Display(Name = "Telefon")]
        [StringLength(20)]
        public string? Phone { get; set; }

        [Display(Name = "Hizmet Bedeli (₺)")]
        [Range(0, 100000, ErrorMessage = "Geçerli bir tutar giriniz!")]
        public decimal ServiceFee { get; set; }

        [Display(Name = "Popüler")]
        public bool IsPopular { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        public bool IsAirport => Type == "Havalimanı";

        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
