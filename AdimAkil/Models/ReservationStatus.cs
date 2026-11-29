using System.ComponentModel.DataAnnotations;

namespace AdimAkil.Models
{
    public enum ReservationStatus
    {
        [Display(Name = "Onay Bekliyor")] Pending = 0,
        [Display(Name = "Onaylandı")] Confirmed = 1,
        [Display(Name = "Kirada")] Active = 2,
        [Display(Name = "Tamamlandı")] Completed = 3,
        [Display(Name = "İptal Edildi")] Cancelled = 4
    }

    public static class ReservationStatusExtensions
    {
        public static string ToText(this ReservationStatus status) => status switch
        {
            ReservationStatus.Pending => "Onay Bekliyor",
            ReservationStatus.Confirmed => "Onaylandı",
            ReservationStatus.Active => "Kirada",
            ReservationStatus.Completed => "Tamamlandı",
            ReservationStatus.Cancelled => "İptal Edildi",
            _ => status.ToString()
        };

        public static string ToBadge(this ReservationStatus status) => status switch
        {
            ReservationStatus.Pending => "warning",
            ReservationStatus.Confirmed => "primary",
            ReservationStatus.Active => "info",
            ReservationStatus.Completed => "success",
            ReservationStatus.Cancelled => "danger",
            _ => "secondary"
        };
    }
}
