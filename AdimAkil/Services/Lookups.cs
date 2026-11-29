namespace AdimAkil.Services
{
    /// <summary>Formlarda kullanılan sabit seçenek listeleri.</summary>
    public static class Lookups
    {
        public static readonly string[] BodyTypes = { "Hatchback", "Sedan", "SUV", "Coupe", "Van", "Karavan" };
        public static readonly string[] FuelTypes = { "Benzin", "Dizel", "Hibrit", "Elektrik", "LPG" };
        public static readonly string[] Transmissions = { "Otomatik", "Manuel" };
        public static readonly string[] LocationTypes = { "Havalimanı", "Şehir Ofisi" };

        public static string FuelIcon(string fuel) => fuel switch
        {
            "Elektrik" => "⚡",
            "Hibrit" => "🍃",
            "Dizel" => "🛢️",
            "LPG" => "🔵",
            _ => "⛽"
        };
    }
}
