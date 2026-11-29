using AdimAkil.Models;

namespace AdimAkil.Services
{
    public class PriceLine
    {
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class PriceQuote
    {
        public bool IsValid { get; set; } = true;
        public string? Error { get; set; }
        public int Days { get; set; }
        public decimal DailyPrice { get; set; }
        public decimal BaseTotal { get; set; }
        public int DiscountRate { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ExtrasTotal { get; set; }
        public decimal Total { get; set; }
        public decimal Deposit { get; set; }
        public List<PriceLine> Lines { get; set; } = new();
    }

    /// <summary>
    /// AdımAkıl fiyatlandırma kuralları. Tüm hesaplama sunucu tarafında yapılır,
    /// AJAX ile anlık olarak arayüze gönderilir.
    /// </summary>
    public static class PriceCalculator
    {
        public const decimal YoungDriverDailyFee = 200m;   // 25 yaş altı
        public const decimal AdditionalDriverDaily = 150m;
        public const decimal ChildSeatDaily = 100m;
        public const decimal FullInsuranceDaily = 350m;
        public const decimal OneWayOtherCityFee = 1500m;   // farklı ile bırakma
        public const decimal OneWaySameCityFee = 300m;     // aynı ilde farklı ofis
        public const int MaxDays = 90;

        public static int GetDiscountRate(int days) =>
            days >= 30 ? 20 : days >= 14 ? 15 : days >= 7 ? 10 : days >= 3 ? 5 : 0;

        public static int GetDays(DateTime pickup, DateTime ret)
        {
            var hours = (ret - pickup).TotalHours;
            var days = (int)Math.Ceiling(hours / 24.0);
            return Math.Max(1, days);
        }

        public static PriceQuote Calculate(Car car, Location? pickup, Location? ret,
            DateTime pickupDate, DateTime returnDate, int driverAge,
            bool additionalDriver, bool childSeat, bool fullInsurance)
        {
            var q = new PriceQuote { DailyPrice = car.DailyPrice, Deposit = car.Deposit };

            if (returnDate <= pickupDate)
                return Fail(q, "Dönüş tarihi alış tarihinden sonra olmalıdır.");
            if (pickupDate < DateTime.Now.AddMinutes(-30))
                return Fail(q, "Alış tarihi geçmiş bir zaman olamaz.");
            if (driverAge < 18)
                return Fail(q, "Sürücü en az 18 yaşında olmalıdır.");
            if (driverAge < car.MinDriverAge)
                return Fail(q, $"Bu araç için minimum sürücü yaşı {car.MinDriverAge}. Akılsız başın cezasını ayaklar çekmesin; size uygun başka bir araç seçelim!");

            q.Days = GetDays(pickupDate, returnDate);
            if (q.Days > MaxDays)
                return Fail(q, $"Online rezervasyon en fazla {MaxDays} gün için yapılabilir. Uzun dönem kiralama için bize ulaşın.");

            q.BaseTotal = car.DailyPrice * q.Days;
            q.Lines.Add(new PriceLine { Title = $"{q.Days} gün × {car.DailyPrice:N0} ₺", Amount = q.BaseTotal });

            q.DiscountRate = GetDiscountRate(q.Days);
            if (q.DiscountRate > 0)
            {
                q.DiscountAmount = Math.Round(q.BaseTotal * q.DiscountRate / 100m, 2);
                q.Lines.Add(new PriceLine { Title = $"Uzun kiralama indirimi (%{q.DiscountRate})", Amount = -q.DiscountAmount });
            }

            decimal extras = 0;
            void AddExtra(string title, decimal amount)
            {
                extras += amount;
                q.Lines.Add(new PriceLine { Title = title, Amount = amount });
            }

            if (driverAge < 25) AddExtra($"Genç sürücü ücreti ({q.Days} gün)", YoungDriverDailyFee * q.Days);
            if (additionalDriver) AddExtra($"Ek sürücü ({q.Days} gün)", AdditionalDriverDaily * q.Days);
            if (childSeat) AddExtra($"Çocuk koltuğu ({q.Days} gün)", ChildSeatDaily * q.Days);
            if (fullInsurance) AddExtra($"Tam kasko güvencesi ({q.Days} gün)", FullInsuranceDaily * q.Days);

            if (pickup != null && pickup.ServiceFee > 0)
                AddExtra($"{pickup.Name} hizmet bedeli", pickup.ServiceFee);
            if (ret != null && pickup != null && ret.Id != pickup.Id)
            {
                if (ret.ServiceFee > 0) AddExtra($"{ret.Name} hizmet bedeli", ret.ServiceFee);
                if (!string.Equals(ret.City, pickup.City, StringComparison.OrdinalIgnoreCase))
                    AddExtra("Farklı ile tek yön bırakma", OneWayOtherCityFee);
                else
                    AddExtra("Farklı ofise bırakma", OneWaySameCityFee);
            }

            q.ExtrasTotal = extras;
            q.Total = q.BaseTotal - q.DiscountAmount + extras;
            return q;
        }

        private static PriceQuote Fail(PriceQuote q, string message)
        {
            q.IsValid = false;
            q.Error = message;
            return q;
        }
    }
}
