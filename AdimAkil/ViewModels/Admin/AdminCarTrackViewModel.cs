namespace AdimAkil.ViewModels
{
    public class AdminCarTrackViewModel
    {
        public string? Plate { get; set; }
        public string? City { get; set; }

        public CarStatusViewModel? Result { get; set; }

        public List<(LocationViewModel Location, List<CarStatusViewModel> Cars)> Board { get; set; } = new();
        public List<CarStatusViewModel> OnTheRoad { get; set; } = new();
        public List<CarStatusViewModel> Unassigned { get; set; } = new();
        public List<string> Cities { get; set; } = new();

        public int TotalCount { get; set; }
        public int InOfficeCount { get; set; }
        public int RentedCount { get; set; }
        public int OverdueCount { get; set; }
    }
}
