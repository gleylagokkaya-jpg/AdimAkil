using AdimAkil.Data;
using AdimAkil.Models;
using AdimAkil.Repositories.Criteria;
using AdimAkil.Services;
using Microsoft.EntityFrameworkCore;

namespace AdimAkil.Repositories
{
    public class FleetItem
    {
        public Car Car { get; set; } = null!;
        public Reservation? ActiveRental { get; set; }
        public Reservation? NextReservation { get; set; }
        public CarState State { get; set; }
    }

    public class CarRepository : GenericRepository<Car>
    {
        public CarRepository(AppDbContext context) : base(context)
        {
        }

        private IQueryable<Car> WithDetails() =>
            _dbSet.AsNoTracking()
                  .Include(c => c.Brand)
                  .Include(c => c.Category)
                  .Include(c => c.CurrentLocation);

        public List<Car> GetListWithDetails()
        {
            return WithDetails().OrderBy(c => c.Brand!.Name).ThenBy(c => c.Model).ToList();
        }

        public List<Car> GetActive()
        {
            return WithDetails().Where(c => c.IsActive)
                .OrderBy(c => c.Brand!.Name).ThenBy(c => c.Model).ToList();
        }

        public Car? GetDetail(int id)
        {
            return WithDetails().FirstOrDefault(c => c.Id == id);
        }

        public List<Car> GetFeatured(int take = 8)
        {
            return WithDetails().Where(c => c.IsActive && c.IsFeatured)
                .OrderBy(c => c.DailyPrice).Take(take).ToList();
        }

        public List<Car> GetSimilar(Car car, int take = 4)
        {
            return WithDetails()
                .Where(c => c.IsActive && c.Id != car.Id && c.CategoryId == car.CategoryId)
                .OrderBy(c => Math.Abs(c.DailyPrice - car.DailyPrice))
                .Take(take).ToList();
        }

        public List<string> GetCities()
        {
            return _dbSet.AsNoTracking()
                .Where(c => c.IsActive && c.CurrentLocationId != null)
                .Select(c => c.CurrentLocation!.City)
                .Distinct().OrderBy(c => c).ToList();
        }

        public bool IsAvailable(int carId, DateTime pickup, DateTime ret, int? excludeReservationId = null)
        {
            return !_context.Reservations.Any(r =>
                r.CarId == carId &&
                r.Status != ReservationStatus.Cancelled &&
                r.Status != ReservationStatus.Completed &&
                (excludeReservationId == null || r.Id != excludeReservationId) &&
                r.PickupDate < ret && pickup < r.ReturnDate);
        }

        public bool PlateExists(string plate, int excludeId = 0)
        {
            var key = PlateHelper.Key(plate);
            return _dbSet.Any(c => c.Id != excludeId && c.Plate.Replace(" ", "") == key);
        }

        public List<Car> Search(CarSearchCriteria f)
        {
            var q = WithDetails().Where(c => c.IsActive);

            if (!string.IsNullOrWhiteSpace(f.CategorySlug))
                q = q.Where(c => c.Category!.Slug == f.CategorySlug);
            if (f.CategoryId.HasValue && f.CategoryId > 0)
                q = q.Where(c => c.CategoryId == f.CategoryId);
            if (f.BrandId.HasValue && f.BrandId > 0)
                q = q.Where(c => c.BrandId == f.BrandId);
            if (!string.IsNullOrWhiteSpace(f.FuelType))
                q = q.Where(c => c.FuelType == f.FuelType);
            if (!string.IsNullOrWhiteSpace(f.Transmission))
                q = q.Where(c => c.Transmission == f.Transmission);
            if (f.MaxPrice.HasValue && f.MaxPrice > 0)
                q = q.Where(c => c.DailyPrice <= f.MaxPrice);
            if (f.DriverAge.HasValue && f.DriverAge > 0)
                q = q.Where(c => c.MinDriverAge <= f.DriverAge);
            if (!string.IsNullOrWhiteSpace(f.City))
                q = q.Where(c => c.CurrentLocation != null && c.CurrentLocation.City == f.City);
            if (!string.IsNullOrWhiteSpace(f.Q))
            {
                var term = f.Q.Trim();
                q = q.Where(c => c.Model.Contains(term) || c.Brand!.Name.Contains(term) || c.Color.Contains(term));
            }

            if (f.HasDates)
            {
                var p = f.PickupDate!.Value;
                var r = f.ReturnDate!.Value;
                q = q.Where(c => !_context.Reservations.Any(res =>
                    res.CarId == c.Id &&
                    res.Status != ReservationStatus.Cancelled &&
                    res.Status != ReservationStatus.Completed &&
                    res.PickupDate < r && p < res.ReturnDate));
            }

            q = f.Sort switch
            {
                "price_desc" => q.OrderByDescending(c => c.DailyPrice),
                "newest" => q.OrderByDescending(c => c.Year).ThenBy(c => c.DailyPrice),
                "brand" => q.OrderBy(c => c.Brand!.Name).ThenBy(c => c.Model),
                _ => q.OrderBy(c => c.DailyPrice)
            };

            return q.ToList();
        }

        public List<Car> SearchByPlate(string term, int take = 8)
        {
            var key = PlateHelper.Key(term);
            if (string.IsNullOrEmpty(key)) return new List<Car>();
            var t = term.Trim();
            return WithDetails()
                .Where(c => c.Plate.Replace(" ", "").Contains(key)
                         || c.Model.Contains(t)
                         || c.Brand!.Name.Contains(t))
                .OrderBy(c => c.Plate.Replace(" ", "").StartsWith(key) ? 0 : 1)
                .ThenBy(c => c.Plate)
                .Take(take).ToList();
        }

        public Car? GetByPlate(string plate)
        {
            var key = PlateHelper.Key(plate);
            return WithDetails().FirstOrDefault(c => c.Plate.Replace(" ", "") == key);
        }

        public (FleetItem Item, List<Reservation> History) GetTracking(int carId, int historyCount = 6)
        {
            var car = GetDetail(carId) ?? throw new KeyNotFoundException();
            var item = BuildFleet(new List<Car> { car }).First();
            var history = _context.Reservations.AsNoTracking()
                .Include(r => r.PickupLocation).Include(r => r.ReturnLocation)
                .Include(r => r.Car).ThenInclude(c => c!.Brand)
                .Where(r => r.CarId == carId)
                .OrderByDescending(r => r.PickupDate)
                .Take(historyCount).ToList();
            return (item, history);
        }

        public List<FleetItem> GetFleet(FleetCriteria f)
        {
            var q = WithDetails();

            if (!string.IsNullOrWhiteSpace(f.Q))
            {
                var t = f.Q.Trim();
                var key = PlateHelper.Key(t);
                q = q.Where(c => c.Plate.Replace(" ", "").Contains(key)
                              || c.Model.Contains(t) || c.Brand!.Name.Contains(t) || c.Color.Contains(t));
            }
            if (f.BrandId.HasValue && f.BrandId > 0) q = q.Where(c => c.BrandId == f.BrandId);
            if (f.CategoryId.HasValue && f.CategoryId > 0) q = q.Where(c => c.CategoryId == f.CategoryId);
            if (f.LocationId.HasValue && f.LocationId > 0) q = q.Where(c => c.CurrentLocationId == f.LocationId);
            if (!string.IsNullOrWhiteSpace(f.City)) q = q.Where(c => c.CurrentLocation != null && c.CurrentLocation.City == f.City);

            q = f.Sort switch
            {
                "plate" => q.OrderBy(c => c.Plate),
                "price" => q.OrderByDescending(c => c.DailyPrice),
                "km" => q.OrderByDescending(c => c.Mileage),
                "location" => q.OrderBy(c => c.CurrentLocation!.City).ThenBy(c => c.CurrentLocation!.Name),
                _ => q.OrderBy(c => c.Brand!.Name).ThenBy(c => c.Model)
            };

            var fleet = BuildFleet(q.ToList());

            if (!string.IsNullOrWhiteSpace(f.Status))
            {
                fleet = f.Status switch
                {
                    "ofiste" => fleet.Where(x => x.State == CarState.InOffice).ToList(),
                    "kirada" => fleet.Where(x => x.State == CarState.Rented || x.State == CarState.Overdue).ToList(),
                    "gecikmis" => fleet.Where(x => x.State == CarState.Overdue).ToList(),
                    "pasif" => fleet.Where(x => x.State == CarState.Passive).ToList(),
                    _ => fleet
                };
            }
            return fleet;
        }

        private List<FleetItem> BuildFleet(List<Car> cars)
        {
            var ids = cars.Select(c => c.Id).ToList();
            var now = DateTime.Now;
            var related = _context.Reservations.AsNoTracking()
                .Include(r => r.PickupLocation).Include(r => r.ReturnLocation)
                .Where(r => ids.Contains(r.CarId) &&
                            (r.Status == ReservationStatus.Active ||
                             ((r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed) && r.ReturnDate >= now)))
                .ToList();

            return cars.Select(car =>
            {
                var mine = related.Where(r => r.CarId == car.Id).ToList();
                var active = mine.Where(r => r.Status == ReservationStatus.Active).OrderBy(r => r.PickupDate).FirstOrDefault();
                var next = mine.Where(r => r.Status != ReservationStatus.Active).OrderBy(r => r.PickupDate).FirstOrDefault();
                return new FleetItem
                {
                    Car = car,
                    ActiveRental = active,
                    NextReservation = next,
                    State = FleetStatus.GetState(car.IsActive, active?.ReturnDate, now)
                };
            }).ToList();
        }

        public (int Count, decimal Avg, decimal Min, decimal Max) GetPriceStats(int? categoryId, int? brandId)
        {
            var q = _dbSet.AsNoTracking().Where(c => c.IsActive);
            if (categoryId.HasValue && categoryId > 0) q = q.Where(c => c.CategoryId == categoryId);
            if (brandId.HasValue && brandId > 0) q = q.Where(c => c.BrandId == brandId);
            var prices = q.Select(c => c.DailyPrice).ToList();
            if (prices.Count == 0) return (0, 0, 0, 0);
            return (prices.Count, Math.Round(prices.Average(), 0), prices.Min(), prices.Max());
        }

        public void ToggleActive(int id)
        {
            var car = _dbSet.Find(id);
            if (car == null) return;
            car.IsActive = !car.IsActive;
            _context.SaveChanges();
        }

        public void ToggleFeatured(int id)
        {
            var car = _dbSet.Find(id);
            if (car == null) return;
            car.IsFeatured = !car.IsFeatured;
            _context.SaveChanges();
        }

        public bool MoveTo(int carId, int locationId)
        {
            var car = _dbSet.Find(carId);
            if (car == null) return false;
            car.CurrentLocationId = locationId;
            _context.SaveChanges();
            return true;
        }
    }
}
