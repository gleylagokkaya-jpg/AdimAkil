namespace AdimAkil.ViewModels
{
    public class AdminRoleListViewModel
    {
        public List<RoleViewModel> Roles { get; set; } = new();
        public int UserCount { get; set; }
    }
}
