namespace AdimAkil.ViewModels
{
    public class AdminLocationListViewModel
    {
        public string? Q { get; set; }
        public string? City { get; set; }
        public List<LocationViewModel> Locations { get; set; } = new();
        public List<string> Cities { get; set; } = new();
    }
}
