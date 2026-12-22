using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AdimAkil.Models
{
    public class AppUser : IdentityUser<int>
    {
        [Display(Name = "Ad Soyad")]
        [StringLength(60)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Kayıt Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<BlogComment> BlogComments { get; set; } = new List<BlogComment>();
        public ICollection<BlogLike> BlogLikes { get; set; } = new List<BlogLike>();
    }
}
