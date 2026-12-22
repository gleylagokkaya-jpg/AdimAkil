using System.ComponentModel.DataAnnotations;

namespace AdimAkil.ViewModels
{
    public class ReservationCheckViewModel
    {
        [Display(Name = "Rezervasyon Kodu")]
        [Required(ErrorMessage = "Rezervasyon kodunu giriniz!")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; } = string.Empty;
    }
}
