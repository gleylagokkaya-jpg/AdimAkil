namespace AdimAkil.ViewModels
{
    public class AdminUserListViewModel
    {
        public string? Q { get; set; }
        public string? Role { get; set; }
        public List<UserRolesViewModel> Users { get; set; } = new();
        public List<RoleViewModel> Roles { get; set; } = new();
    }
}
