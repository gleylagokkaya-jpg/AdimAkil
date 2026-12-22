namespace AdimAkil.ViewModels
{
    public class LocationListViewModel
    {
        public List<LocationViewModel> Locations { get; set; } = new();
        public List<(string City, int Count)> Cities { get; set; } = new();
        public string? City { get; set; }
    }
}
