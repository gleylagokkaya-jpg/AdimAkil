using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AdimAkil.Models
{
    public class AppRole : IdentityRole<int>
    {
        public AppRole() { }

        public AppRole(string name, string? description = null) : base(name)
        {
            Description = description;
        }

        [Display(Name = "Açıklama")]
        [StringLength(200)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Staff = "Personel";
        public const string Member = "Uye";

        public const string PanelRoles = Admin + "," + Staff;

        public static readonly string[] System = { Admin, Staff, Member };
    }
}
