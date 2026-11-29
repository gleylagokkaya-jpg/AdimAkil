using System.ComponentModel.DataAnnotations;

namespace AdimAkil.Models
{
    public class AppUser
    {
        public int Id { get; set; }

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
        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(200)]
        public string PasswordHash { get; set; } = string.Empty;

        [Display(Name = "Rol")]
        [StringLength(20)]
        public string Role { get; set; } = "Uye";

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Kayıt Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
