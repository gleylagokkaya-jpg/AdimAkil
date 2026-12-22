namespace AdimAkil.ViewModels
{
    public class CarVisualViewModel
    {
        public string BodyType { get; set; } = "Sedan";
        public string ColorHex { get; set; } = "#e5e7eb";
        public string? Color { get; set; }
        public string? ImageUrl { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}
