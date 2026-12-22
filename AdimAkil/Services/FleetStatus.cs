using System.Text.RegularExpressions;

namespace AdimAkil.Services
{
    public enum CarState
    {
        InOffice = 0,
        Rented = 1,
        Overdue = 2,
        Passive = 3
    }

    public static class FleetStatus
    {
        public static CarState GetState(bool isActive, DateTime? activeReturnDate, DateTime now)
        {
            if (activeReturnDate.HasValue)
                return activeReturnDate.Value < now ? CarState.Overdue : CarState.Rented;
            return isActive ? CarState.InOffice : CarState.Passive;
        }

        public static string ToText(this CarState state) => state switch
        {
            CarState.InOffice => "Ofiste",
            CarState.Rented => "Kirada",
            CarState.Overdue => "Gecikmiş iade",
            CarState.Passive => "Pasif",
            _ => state.ToString()
        };

        public static string ToBadge(this CarState state) => state switch
        {
            CarState.InOffice => "success",
            CarState.Rented => "info",
            CarState.Overdue => "danger",
            CarState.Passive => "secondary",
            _ => "secondary"
        };

        public static string ToIcon(this CarState state) => state switch
        {
            CarState.InOffice => "🅿️",
            CarState.Rented => "🛣️",
            CarState.Overdue => "⏰",
            CarState.Passive => "🔧",
            _ => "•"
        };
    }

    public static class PlateHelper
    {
        public const string Pattern = @"^\s*(0[1-9]|[1-7][0-9]|8[01])\s*[A-Za-z]{1,3}\s*[0-9]{2,4}\s*$";

        public static string Key(string? plate) =>
            Regex.Replace((plate ?? string.Empty).ToUpperInvariant(), "[^A-Z0-9]", "");

        public static string Format(string? plate)
        {
            var key = Key(plate);
            var m = Regex.Match(key, "^([0-9]{2})([A-Z]{1,3})([0-9]{2,4})$");
            return m.Success ? $"{m.Groups[1].Value} {m.Groups[2].Value} {m.Groups[3].Value}" : key;
        }
    }
}
