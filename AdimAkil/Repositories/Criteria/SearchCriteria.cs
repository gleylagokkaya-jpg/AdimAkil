using AdimAkil.Models;

namespace AdimAkil.Repositories.Criteria
{
    public class CarSearchCriteria
    {
        public int? PickupLocationId { get; set; }
        public int? ReturnLocationId { get; set; }
        public DateTime? PickupDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int? DriverAge { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? City { get; set; }
        public string? Sort { get; set; }
        public string? Q { get; set; }
        public string? CategorySlug { get; set; }

        public bool HasDates => PickupDate.HasValue && ReturnDate.HasValue && ReturnDate > PickupDate;
    }

    public class FleetCriteria
    {
        public string? Q { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public int? LocationId { get; set; }
        public string? City { get; set; }

        public string? Status { get; set; }
        public string? Sort { get; set; }
    }

    public class ReservationSearchCriteria
    {
        public ReservationStatus? Status { get; set; }

        public string? Q { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int? LocationId { get; set; }
        public int? CarId { get; set; }
        public string? Sort { get; set; }
    }

    public class ReportCriteria
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int? LocationId { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public ReservationStatus? Status { get; set; }
        public bool IncludeCancelled { get; set; }
    }

    public class BlogSearchCriteria
    {
        public string? Q { get; set; }
        public string? Tag { get; set; }

        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 6;
    }
}
