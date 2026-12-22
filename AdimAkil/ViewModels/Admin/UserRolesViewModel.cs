namespace AdimAkil.ViewModels
{
    public class UserRolesViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ReservationCount { get; set; }

        public List<string> Roles { get; set; } = new();

        public List<string> SelectedRoles { get; set; } = new();

        public List<RoleViewModel> AllRoles { get; set; } = new();
    }
}
