using AdimAkil.Data;
using AdimAkil.Models;
using AdimAkil.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AdimAkil.Repositories
{
    public class CarRepository : GenericRepository<Car>
    {
        public CarRepository(AppDbContext context) : base(context)
        {
        }

        private IQueryable<Car> WithDetails() =>
            _dbSet.AsNoTracking().Include(c => c.Brand).Include(c => c.Category);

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

        public List<Car> GetByCategorySlug(string slug)
        {
            return WithDetails().Where(c => c.IsActive && c.Category!.Slug == slug)
                .OrderBy(c => c.DailyPrice).ToList();
        }

        /// <summary>Verilen tarihlerde (iptal edilmemiş) rezervasyonu çakışan araç var mı?</summary>
        public bool IsAvailable(int carId, DateTime pickup, DateTime ret, int? excludeReservationId = null)
        {
            return !_context.Reservations.Any(r =>
                r.CarId == carId &&
                r.Status != ReservationStatus.Cancelled &&
                r.Status != ReservationStatus.Completed &&
                (excludeReservationId == null || r.Id != excludeReservationId) &&
                r.PickupDate < ret && pickup < r.ReturnDate);
        }

        /// <summary>Ana sayfa arama formu ve araç listesi filtreleri.</summary>
        public List<Car> Search(CarFilterViewModel f, string? categorySlug = null)
        {
            var q = WithDetails().Where(c => c.IsActive);

            if (!string.IsNullOrWhiteSpace(categorySlug))
                q = q.Where(c => c.Category!.Slug == categorySlug);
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
            if (!string.IsNullOrWhiteSpace(f.Q))
                q = q.Where(c => c.Model.Contains(f.Q) || c.Brand!.Name.Contains(f.Q) || c.Color.Contains(f.Q));

            // Seçilen tarihlerde dolu olan araçları çıkar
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

        /// <summary>Ortalama ücret hesaplayıcı için seçilen kriterlere göre günlük fiyat istatistiği.</summary>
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
    }
}
