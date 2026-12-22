using System.ComponentModel.DataAnnotations;

namespace AdimAkil.ViewModels
{
    public class RoleViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol adını giriniz!")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Rol adı 2 - 30 karakter olmalıdır!")]
        [RegularExpression(@"^[A-Za-zÇĞİÖŞÜçğıöşü]+$", ErrorMessage = "Rol adı boşluksuz, sadece harflerden oluşmalıdır!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(200)]
        public string? Description { get; set; }

        public int UserCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsSystem { get; set; }

        public bool Selected { get; set; }
    }
}
