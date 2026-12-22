using System.ComponentModel.DataAnnotations;

namespace AdimAkil.ViewModels
{
    public class ContactViewModel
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

        [Display(Name = "Konu")]
        [Required(ErrorMessage = "Konu giriniz!")]
        [StringLength(100)]
        public string Subject { get; set; } = string.Empty;

        [Display(Name = "Mesaj")]
        [Required(ErrorMessage = "Mesajınızı yazınız!")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Mesaj en az 10 karakter olmalıdır!")]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
        public List<LocationViewModel> Offices { get; set; } = new();
    }
}
