using System.ComponentModel.DataAnnotations;

namespace AdimAkil.ViewModels
{
    public class BrandViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Marka Adı")]
        [Required(ErrorMessage = "Marka adını giriniz!")]
        [StringLength(40, ErrorMessage = "En fazla 40 karakter olabilir!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Menşei")]
        [StringLength(40)]
        public string? Country { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(300)]
        public string? Description { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        public int CarCount { get; set; }
        public List<string> CarColors { get; set; } = new();
    }
}
