using System.ComponentModel.DataAnnotations;

namespace AdimAkil.ViewModels
{
    public class BlogPostViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık giriniz!")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Özet")]
        [Required(ErrorMessage = "Özet giriniz!")]
        [StringLength(300)]
        public string Summary { get; set; } = string.Empty;

        [Display(Name = "İçerik")]
        [Required(ErrorMessage = "İçerik giriniz!")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Etiket")]
        [StringLength(40)]
        public string? Tag { get; set; }

        [Display(Name = "Kapak Emojisi")]
        [StringLength(10)]
        public string? CoverEmoji { get; set; }

        [Display(Name = "Kapak Görsel URL (opsiyonel)")]
        [StringLength(300)]
        public string? ImageUrl { get; set; }

        [Display(Name = "Yazar")]
        [Required(ErrorMessage = "Yazar giriniz!")]
        [StringLength(60)]
        public string Author { get; set; } = "AdımAkıl Ekibi";

        [Display(Name = "Yayında")]
        public bool IsPublished { get; set; } = true;

        public string? Slug { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ViewCount { get; set; }
    }
}
