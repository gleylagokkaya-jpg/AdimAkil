namespace AdimAkil.ViewModels
{
    public class AccessDeniedViewModel
    {
        public string? ReturnUrl { get; set; }
        public string? UserFullName { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
