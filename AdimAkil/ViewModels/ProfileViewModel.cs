using System.ComponentModel.DataAnnotations;

namespace AdimAkil.ViewModels
{
    public class ProfileViewModel
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad giriniz!")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "Ad soyad 3 - 60 karakter olmalıdır!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [Phone(ErrorMessage = "Geçerli bir telefon giriniz!")]
        public string? Phone { get; set; }

        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<string> Roles { get; set; } = new();
        public int ReservationCount { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
    }
}
