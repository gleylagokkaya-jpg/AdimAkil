using System.ComponentModel.DataAnnotations;

namespace AdimAkil.ViewModels
{
    public class LoginViewModel
    {
        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre giriniz!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni hatırla")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
