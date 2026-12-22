using System.Globalization;
using System.Text;
using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Repositories.Criteria;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.PanelRoles)]
    public class ReportsController : Controller
    {
        private readonly ReservationRepository _reservationRepository;
        private readonly CarRepository _carRepository;
        private readonly LocationRepository _locationRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly BrandRepository _brandRepository;
        private readonly IMapper _mapper;

        public ReportsController(ReservationRepository reservationRepository, CarRepository carRepository,
            LocationRepository locationRepository, CategoryRepository categoryRepository,
            BrandRepository brandRepository, IMapper mapper)
        {
            _reservationRepository = reservationRepository;
            _carRepository = carRepository;
            _locationRepository = locationRepository;
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepository;
            _mapper = mapper;
        }

        public IActionResult Index(AdminReportViewModel model)
        {
            model.From ??= DateTime.Today.AddMonths(-3);
            model.To ??= DateTime.Today.AddMonths(1);
            if (model.To < model.From) (model.From, model.To) = (model.To, model.From);

            var list = _reservationRepository.GetForReport(_mapper.Map<ReportCriteria>(model));
            Calculate(model, list);

            model.Locations = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetList().OrderBy(l => l.City).ThenBy(l => l.Name).ToList());
            model.Categories = _mapper.Map<List<CategoryViewModel>>(_categoryRepository.GetList().OrderBy(c => c.SortOrder).ToList());
            model.Brands = _mapper.Map<List<BrandViewModel>>(_brandRepository.GetList().OrderBy(b => b.Name).ToList());
            return View(model);
        }

        private void Calculate(AdminReportViewModel model, List<Reservation> list)
        {
            var billable = list.Where(r => r.Status != ReservationStatus.Cancelled).ToList();
            var tr = new CultureInfo("tr-TR");

            model.Rows = _mapper.Map<List<ReservationCardViewModel>>(list);
            model.Rows.ForEach(r => r.ShowCancel = false);
            model.ReservationCount = list.Count;
            model.CancelledCount = list.Count(r => r.Status == ReservationStatus.Cancelled);
            model.TotalRevenue = billable.Sum(r => r.TotalPrice);
            model.TotalDays = billable.Sum(r => r.TotalDays);
            model.AverageRevenue = billable.Count == 0 ? 0 : Math.Round(model.TotalRevenue / billable.Count, 0);
            model.AverageDays = billable.Count == 0 ? 0 : Math.Round(billable.Average(r => r.TotalDays), 1);
            model.CustomerCount = list.Select(r => r.Email.ToLower()).Distinct().Count();

            var periodDays = Math.Max(1, (model.To!.Value.Date - model.From!.Value.Date).Days + 1);
            var carCount = _carRepository.Count(c => c.IsActive
                && (model.CategoryId == null || model.CategoryId == 0 || c.CategoryId == model.CategoryId)
                && (model.BrandId == null || model.BrandId == 0 || c.BrandId == model.BrandId));
            model.OccupancyRate = carCount == 0 ? 0 : Math.Min(100, Math.Round(model.TotalDays * 100.0 / (carCount * periodDays), 1));

            List<(string Label, int Count, int Days, decimal Revenue)> Group(Func<Reservation, string> key) =>
                billable.GroupBy(key)
                        .Select(g => (Label: g.Key, Count: g.Count(), Days: g.Sum(r => r.TotalDays), Revenue: g.Sum(r => r.TotalPrice)))
                        .OrderByDescending(x => x.Revenue).ToList();

            model.ByLocation = Group(r => r.PickupLocation?.Name ?? "-");
            model.ByCategory = Group(r => r.Car?.Category?.Name ?? "-");
            model.ByBrand = Group(r => r.Car?.Brand?.Name ?? "-");
            model.TopCars = Group(r => $"{r.Car?.Plate} · {r.Car?.FullName}").Take(10).ToList();
            model.ByMonth = billable.GroupBy(r => new DateTime(r.PickupDate.Year, r.PickupDate.Month, 1))
                .OrderBy(g => g.Key)
                .Select(g => (Label: g.Key.ToString("MMMM yyyy", tr), Count: g.Count(), Days: g.Sum(r => r.TotalDays), Revenue: g.Sum(r => r.TotalPrice)))
                .ToList();
            model.ByStatus = list.GroupBy(r => r.Status)
                .OrderBy(g => g.Key)
                .Select(g => (Label: g.Key.ToText(), Count: g.Count(), Days: g.Sum(r => r.TotalDays), Revenue: g.Sum(r => r.TotalPrice)))
                .ToList();
        }

        public IActionResult Export(AdminReportViewModel model)
        {
            model.From ??= DateTime.Today.AddMonths(-3);
            model.To ??= DateTime.Today.AddMonths(1);
            var list = _reservationRepository.GetForReport(_mapper.Map<ReportCriteria>(model));
            var rows = _mapper.Map<List<ReservationCardViewModel>>(list);

            static string Cell(string? v) => "\"" + (v ?? "").Replace("\"", "\"\"") + "\"";
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(";", new[] { "Kod", "Durum", "Plaka", "Araç", "Müşteri", "E-posta", "Telefon",
                "Alış Yeri", "Alış Tarihi", "Dönüş Yeri", "Dönüş Tarihi", "Gün", "Günlük Fiyat", "Ek Hizmetler", "Toplam" }.Select(Cell)));
            foreach (var r in rows)
            {
                sb.AppendLine(string.Join(";", new[]
                {
                    Cell(r.Code), Cell(r.StatusText), Cell(r.CarPlate), Cell(r.CarFullName), Cell(r.FullName), Cell(r.Email), Cell(r.Phone),
                    Cell(r.PickupLocationName), Cell(r.PickupDate.ToString("dd.MM.yyyy HH:mm")),
                    Cell(r.ReturnLocationName), Cell(r.ReturnDate.ToString("dd.MM.yyyy HH:mm")),
                    r.TotalDays.ToString(), r.DailyPrice.ToString("0.00"), r.ExtrasTotal.ToString("0.00"), r.TotalPrice.ToString("0.00")
                }));
            }
            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            var name = $"AdimAkil-Rapor-{model.From:yyyyMMdd}-{model.To:yyyyMMdd}.csv";
            return File(bytes, "text/csv; charset=utf-8", name);
        }
    }
}
