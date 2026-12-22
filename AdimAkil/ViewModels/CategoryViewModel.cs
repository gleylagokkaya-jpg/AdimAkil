using System.ComponentModel.DataAnnotations;

namespace AdimAkil.ViewModels
{
    public class CategoryViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori adını giriniz!")]
        [StringLength(50, ErrorMessage = "En fazla 50 karakter olabilir!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Kısa Ad (URL)")]
        [StringLength(60)]
        public string? Slug { get; set; }

        [Display(Name = "İkon (emoji)")]
        [StringLength(10)]
        public string? Icon { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(300)]
        public string? Description { get; set; }

        [Display(Name = "Sıra")]
        public int SortOrder { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        public int CarCount { get; set; }
    }
}
