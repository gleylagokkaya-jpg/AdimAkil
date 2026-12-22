using AdimAkil.Models;
using AdimAkil.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace AdimAkil.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var db = services.GetRequiredService<AppDbContext>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<AppRole>>();

            await SeedRolesAndUsersAsync(userManager, roleManager);
            if (db.Brands.Any()) return;
            Seed(db);
        }

        private static void Seed(AppDbContext db)
        {
            var cats = new Dictionary<string, Category>
            {
                ["Ekonomik"] = new Category { Name = "Ekonomik", Slug = "ekonomik", Icon = "💸", SortOrder = 1, Description = "Şehir içi ve kısa yolculuklar için az yakan, kolay park edilen araçlar." },
                ["Konfor"] = new Category { Name = "Konfor", Slug = "konfor", Icon = "🛋️", SortOrder = 2, Description = "Uzun yolda yormayan, geniş bagajlı orta sınıf sedanlar." },
                ["SUV"] = new Category { Name = "SUV", Slug = "suv", Icon = "⛰️", SortOrder = 3, Description = "Yüksek sürüş pozisyonu, geniş iç hacim ve her yola uygunluk." },
                ["Premium"] = new Category { Name = "Premium", Slug = "premium", Icon = "💎", SortOrder = 4, Description = "Özel günler ve iş seyahatleri için üst segment araçlar." },
                ["Elektrikli"] = new Category { Name = "Elektrikli", Slug = "elektrikli", Icon = "⚡", SortOrder = 5, Description = "Sıfır emisyon, sessiz sürüş, düşük enerji maliyeti." },
                ["Aile & Ticari"] = new Category { Name = "Aile & Ticari", Slug = "aile-ticari", Icon = "👨‍👩‍👧", SortOrder = 6, Description = "Kalabalık aileler ve gruplar için 7-9 kişilik araçlar." },
                ["Karavan"] = new Category { Name = "Karavan", Slug = "karavan", Icon = "🏕️", SortOrder = 7, Description = "Mutfağı, yatağı ve özgürlüğüyle tekerlekli eviniz." }
            };
            db.Categories.AddRange(cats.Values);

            var brandList = new (string Name, string Country)[]
            {
                ("Fiat", "İtalya"), ("Renault", "Fransa"), ("Toyota", "Japonya"), ("Volkswagen", "Almanya"),
                ("Hyundai", "Güney Kore"), ("Peugeot", "Fransa"), ("Dacia", "Romanya"), ("Honda", "Japonya"),
                ("Ford", "ABD"), ("Nissan", "Japonya"), ("BMW", "Almanya"), ("Mercedes-Benz", "Almanya"),
                ("Audi", "Almanya"), ("Tesla", "ABD"), ("Togg", "Türkiye"), ("Skoda", "Çekya"),
                ("Opel", "Almanya"), ("Citroën", "Fransa"), ("Kia", "Güney Kore"), ("BYD", "Çin")
            };
            var brands = brandList.ToDictionary(b => b.Name, b => new Brand { Name = b.Name, Country = b.Country });
            db.Brands.AddRange(brands.Values);

            Car C(string brand, string cat, string model, int year, string color, string hex, string body,
                  string fuel, string trans, int seats, int doors, int lug, string engine, string cons,
                  decimal daily, decimal deposit, int minAge, int licYears, string features,
                  bool featured = false, int? sleep = null, string? desc = null) => new Car
            {
                Brand = brands[brand], Category = cats[cat], Model = model, Year = year, Color = color, ColorHex = hex,
                BodyType = body, FuelType = fuel, Transmission = trans, Seats = seats, Doors = doors, Luggage = lug,
                EngineInfo = engine, Consumption = cons, DailyPrice = daily, Deposit = deposit, MinDriverAge = minAge,
                MinLicenseYears = licYears, Features = features, IsFeatured = featured, SleepingCapacity = sleep,
                Description = desc ?? $"{brand} {model}; {color.ToLower()} rengi, {fuel.ToLower()} motoru ve {trans.ToLower()} şanzımanıyla AdımAkıl filosunda. Teslimattan önce 40 noktalı kontrolden geçirilir.",
                IsActive = true, CreatedAt = DateTime.Now
            };

            const string basic = "Klima,Bluetooth,USB-C,Hız Sabitleyici";
            const string comfort = "Dijital Klima,Apple CarPlay,Android Auto,Geri Görüş Kamerası,Park Sensörü,Şerit Takip";
            const string premium = "Deri Koltuk,Isıtmalı Koltuk,Navigasyon,360° Kamera,Adaptif Hız Sabitleyici,Panoramik Cam Tavan,Kablosuz Şarj";
            const string ev = "Hızlı Şarj (DC),Isı Pompası,Büyük Ekran,OTA Güncelleme,Adaptif Hız Sabitleyici,Kablosuz Şarj";

            var cars = new List<Car>
            {
                C("Fiat", "Ekonomik", "Egea Sedan", 2025, "Buz Beyazı", "#f1f3f5", "Sedan", "Dizel", "Manuel", 5, 4, 3, "1.6 Multijet 130 HP", "4,6 lt / 100 km", 1450, 5000, 21, 1, basic + ",Geniş Bagaj (520 lt)"),
                C("Renault", "Ekonomik", "Clio", 2025, "Ateş Kırmızısı", "#c81e1e", "Hatchback", "Benzin", "Otomatik", 5, 5, 2, "1.0 TCe 90 HP X-Tronic", "5,4 lt / 100 km", 1550, 5000, 21, 1, basic + ",Apple CarPlay", true),
                C("Hyundai", "Ekonomik", "i20", 2024, "Okyanus Mavisi", "#1f5fae", "Hatchback", "Benzin", "Otomatik", 5, 5, 2, "1.0 T-GDI 100 HP DCT", "5,3 lt / 100 km", 1500, 5000, 21, 1, basic + ",Şerit Takip"),
                C("Dacia", "Ekonomik", "Sandero Stepway", 2025, "Kumul Turuncusu", "#d9772b", "Hatchback", "LPG", "Manuel", 5, 5, 2, "1.0 ECO-G 100 HP (Benzin + LPG)", "Fabrikasyon LPG", 1350, 4000, 21, 1, basic + ",Tavan Rayı"),
                C("Peugeot", "Ekonomik", "208", 2025, "Güneş Sarısı", "#f2c230", "Hatchback", "Benzin", "Otomatik", 5, 5, 2, "1.2 PureTech 100 HP", "5,2 lt / 100 km", 1600, 5000, 21, 1, basic + ",i-Cockpit Gösterge"),
                C("Toyota", "Ekonomik", "Yaris Hybrid", 2024, "Gümüş Gri", "#a7adb5", "Hatchback", "Hibrit", "Otomatik", 5, 5, 2, "1.5 Hybrid 116 HP e-CVT", "3,8 lt / 100 km", 1650, 5000, 21, 1, basic + ",Toyota Safety Sense"),
                C("Opel", "Ekonomik", "Corsa", 2024, "Gece Mavisi", "#1c2a4a", "Hatchback", "Benzin", "Manuel", 5, 5, 2, "1.2 75 HP", "5,5 lt / 100 km", 1400, 4000, 21, 1, basic),
                C("Citroën", "Ekonomik", "C3", 2025, "Kireç Yeşili", "#9bc53d", "Hatchback", "Benzin", "Manuel", 5, 5, 2, "1.2 PureTech 100 HP", "5,6 lt / 100 km", 1350, 4000, 21, 1, basic + ",Advanced Comfort Koltuk"),

                C("Toyota", "Konfor", "Corolla Hybrid", 2025, "Platin Gümüş", "#c0c4c8", "Sedan", "Hibrit", "Otomatik", 5, 4, 3, "1.8 Hybrid 140 HP e-CVT", "4,4 lt / 100 km", 1950, 7500, 21, 2, comfort, true),
                C("Honda", "Konfor", "Civic Sedan", 2024, "Lacivert", "#1e2b52", "Sedan", "Benzin", "Otomatik", 5, 4, 3, "1.5 VTEC Turbo 182 HP CVT", "6,4 lt / 100 km", 2100, 7500, 23, 2, comfort),
                C("Skoda", "Konfor", "Octavia", 2025, "Yarış Mavisi", "#2a6fdb", "Sedan", "Dizel", "Otomatik", 5, 4, 4, "2.0 TDI 150 HP DSG", "4,7 lt / 100 km", 2300, 7500, 23, 2, comfort + ",600 lt Bagaj"),
                C("Renault", "Konfor", "Megane Sedan", 2024, "Titanyum Gri", "#6b7178", "Sedan", "Dizel", "Otomatik", 5, 4, 3, "1.5 Blue dCi 115 HP EDC", "4,5 lt / 100 km", 1900, 6000, 21, 2, comfort),
                C("Volkswagen", "Konfor", "Passat Variant", 2025, "Derin Siyah", "#15171b", "Sedan", "Benzin", "Otomatik", 5, 5, 5, "1.5 eTSI 150 HP DSG", "5,6 lt / 100 km", 3200, 12000, 25, 3, comfort + ",690 lt Bagaj,Masaj Fonksiyonlu Koltuk"),

                C("Dacia", "SUV", "Duster", 2025, "Haki Yeşil", "#6b7a4a", "SUV", "LPG", "Manuel", 5, 5, 3, "1.0 ECO-G 100 HP (Benzin + LPG)", "Fabrikasyon LPG", 2000, 6000, 21, 2, basic + ",Yüksek Yerden Yükseklik"),
                C("Peugeot", "SUV", "2008", 2025, "Selenyum Gri", "#5b6168", "SUV", "Benzin", "Otomatik", 5, 5, 3, "1.2 PureTech 130 HP EAT8", "5,9 lt / 100 km", 2300, 7500, 23, 2, comfort),
                C("Nissan", "SUV", "Qashqai e-Power", 2025, "İnci Beyazı", "#eef0f2", "SUV", "Hibrit", "Otomatik", 5, 5, 4, "1.5 e-Power 190 HP", "5,3 lt / 100 km", 2700, 9000, 23, 2, comfort + ",ProPILOT", true),
                C("Hyundai", "SUV", "Tucson Hybrid", 2025, "Orman Yeşili", "#2f4f3a", "SUV", "Hibrit", "Otomatik", 5, 5, 4, "1.6 T-GDI HEV 215 HP", "5,6 lt / 100 km", 2900, 10000, 25, 3, comfort + ",Panoramik Cam Tavan"),
                C("Toyota", "SUV", "C-HR Hybrid", 2024, "Bakır Turuncu", "#b8642e", "SUV", "Hibrit", "Otomatik", 5, 5, 2, "1.8 Hybrid 140 HP", "4,8 lt / 100 km", 2600, 9000, 23, 2, comfort),
                C("Kia", "SUV", "Sportage", 2025, "Gece Siyahı", "#16181d", "SUV", "Dizel", "Otomatik", 5, 5, 4, "1.6 CRDi 136 HP DCT", "5,4 lt / 100 km", 2800, 10000, 25, 3, comfort + ",Çift Kavisli Ekran"),

                C("BMW", "Premium", "320i Sedan", 2025, "Derin Mavi", "#1a4fb5", "Sedan", "Benzin", "Otomatik", 5, 4, 3, "2.0 TwinPower Turbo 170 HP", "6,3 lt / 100 km", 5200, 25000, 25, 3, premium, true),
                C("Mercedes-Benz", "Premium", "C 200", 2025, "Obsidyen Siyahı", "#111317", "Sedan", "Benzin", "Otomatik", 5, 4, 3, "1.5 EQ Boost 204 HP 9G-Tronic", "6,6 lt / 100 km", 5600, 30000, 27, 3, premium + ",Ambiyans Aydınlatma", true),
                C("Audi", "Premium", "A6 Sedan", 2024, "Ay Gümüşü", "#b9bec4", "Sedan", "Dizel", "Otomatik", 5, 4, 4, "2.0 TDI 204 HP S tronic", "5,4 lt / 100 km", 6200, 30000, 27, 3, premium + ",Sanal Kokpit"),
                C("Ford", "Premium", "Mustang GT", 2024, "Yarış Kırmızısı", "#b3121b", "Coupe", "Benzin", "Otomatik", 4, 2, 2, "5.0 V8 446 HP", "12,4 lt / 100 km", 8500, 50000, 28, 5, "Deri Koltuk,Launch Control,Aktif Egzoz,Dijital Kokpit,B&O Ses Sistemi", true, null, "Hayallerinizdeki V8 bir hafta sonuna sığar mı? Sığar. Ama sorumlulukla: AdımAkıl'da Mustang için 28 yaş ve 5 yıllık ehliyet şartı var."),

                C("Togg", "Elektrikli", "T10X V2 RWD Uzun Menzil", 2025, "Ege Mavisi", "#2b7fa3", "SUV", "Elektrik", "Otomatik", 5, 5, 3, "88,5 kWh – 218 HP", "523 km menzil (WLTP)", 3500, 15000, 23, 2, ev + ",Trumore Dijital Platform", true, null, "Türkiye'nin yerli akıllı cihazı. Uzun menzilli bataryası ile İstanbul – Ankara arasını tek şarjla rahatlıkla gidebilirsiniz."),
                C("Tesla", "Elektrikli", "Model Y Long Range", 2025, "Kristal Beyaz", "#f5f6f7", "SUV", "Elektrik", "Otomatik", 5, 5, 4, "AWD Çift Motor", "~600 km menzil (WLTP)", 4200, 20000, 25, 3, ev + ",Cam Tavan,Supercharger Erişimi", true),
                C("Tesla", "Elektrikli", "Model 3", 2025, "Kiraz Kırmızısı", "#a3161f", "Sedan", "Elektrik", "Otomatik", 5, 4, 3, "RWD Tek Motor", "~550 km menzil (WLTP)", 3900, 20000, 25, 3, ev + ",Cam Tavan"),
                C("BYD", "Elektrikli", "Atto 3", 2025, "Yosun Yeşili", "#4f6b4c", "SUV", "Elektrik", "Otomatik", 5, 5, 3, "60,5 kWh Blade Batarya – 204 HP", "~420 km menzil (WLTP)", 2900, 12000, 23, 2, ev),
                C("Renault", "Elektrikli", "Megane E-Tech", 2024, "Elektrik Mavisi", "#2563eb", "Hatchback", "Elektrik", "Otomatik", 5, 5, 2, "60 kWh – 220 HP", "~450 km menzil (WLTP)", 2700, 12000, 23, 2, ev),

                C("Fiat", "Aile & Ticari", "Doblo Combi", 2024, "Kar Beyazı", "#f4f4f2", "Van", "Dizel", "Manuel", 7, 5, 4, "1.5 BlueHDi 100 HP", "5,8 lt / 100 km", 1800, 6000, 21, 2, basic + ",Sürgülü Kapı,7 Koltuk"),
                C("Ford", "Aile & Ticari", "Tourneo Custom", 2025, "Granit Gri", "#474c55", "Van", "Dizel", "Otomatik", 9, 5, 6, "2.0 EcoBlue 170 HP", "7,4 lt / 100 km", 3400, 15000, 25, 3, comfort + ",9 Koltuk,Çift Sürgülü Kapı"),
                C("Mercedes-Benz", "Aile & Ticari", "Vito Tourer", 2024, "Kuzgun Siyahı", "#1a1c20", "Van", "Dizel", "Otomatik", 9, 5, 6, "2.0 CDI 163 HP", "7,8 lt / 100 km", 4200, 20000, 25, 3, comfort + ",VIP Koltuk Düzeni"),

                C("Fiat", "Karavan", "Ducato Motokaravan", 2024, "Kar Beyazı", "#f4f4f2", "Karavan", "Dizel", "Manuel", 4, 3, 6, "2.2 Multijet 140 HP", "10,5 lt / 100 km", 5500, 30000, 25, 3, "Mutfak,Buzdolabı,WC & Duş,Isıtıcı,Güneş Paneli,Tente,100 lt Temiz Su", true, 4, "4 kişilik tam donanımlı motokaravan. Kamp masası, sandalyeler ve mutfak seti kiraya dahildir."),
                C("Ford", "Karavan", "Transit Alkovlu Karavan", 2025, "Arktik Beyaz", "#eef2f4", "Karavan", "Dizel", "Otomatik", 6, 3, 8, "2.0 EcoBlue 170 HP", "11 lt / 100 km", 6500, 35000, 25, 3, "Mutfak,Buzdolabı,WC & Duş,Klima,Isıtıcı,Tente,Bisiklet Taşıyıcı,Geri Görüş Kamerası", false, 6, "Kalabalık aileler için alkov yataklı 6 kişilik karavan. Kabin üstündeki yatak çocukların favorisi."),
                C("Volkswagen", "Karavan", "California Ocean", 2025, "Mercan Turuncusu", "#e0703a", "Van", "Dizel", "Otomatik", 4, 4, 3, "2.0 TDI 150 HP DSG", "8 lt / 100 km", 6900, 35000, 25, 3, "Açılır Tavan Yatak,Mini Mutfak,Buzdolabı,Bağımsız Isıtıcı,Kamp Masası,Tente", true, 4, "Şehirde normal bir minivan, doğada ise açılır tavanıyla iki katlı bir kamp evi."),
                C("Mercedes-Benz", "Karavan", "Marco Polo", 2024, "Çelik Gri", "#6d737b", "Van", "Dizel", "Otomatik", 4, 4, 3, "2.0 CDI 190 HP", "8,4 lt / 100 km", 7500, 40000, 27, 3, "Açılır Tavan Yatak,Mutfak Ünitesi,Buzdolabı,Bağımsız Isıtıcı,Deri Koltuk,Ambiyans Aydınlatma", false, 4),
                C("Citroën", "Karavan", "Jumper Kamp Karavanı", 2023, "Kum Beji", "#d8c9a6", "Karavan", "Dizel", "Manuel", 4, 3, 5, "2.2 BlueHDi 140 HP", "10 lt / 100 km", 4800, 25000, 25, 3, "Mutfak,Buzdolabı,Portatif WC,Isıtıcı,Güneş Paneli,Tente", false, 3)
            };

            var locations = new List<Location>
            {
                new() { Name = "İstanbul Havalimanı", City = "İstanbul", Type = "Havalimanı", Code = "IST", ServiceFee = 400, IsPopular = true, Address = "Dış Hatlar Geliş Katı, Araç Kiralama Bankoları", Phone = "0 (212) 000 00 01" },
                new() { Name = "Sabiha Gökçen Havalimanı", City = "İstanbul", Type = "Havalimanı", Code = "SAW", ServiceFee = 350, IsPopular = true, Address = "İç Hatlar Geliş Katı, Kapı 2 Karşısı", Phone = "0 (216) 000 00 02" },
                new() { Name = "Ankara Esenboğa Havalimanı", City = "Ankara", Type = "Havalimanı", Code = "ESB", ServiceFee = 300, IsPopular = true, Address = "Geliş Katı, Otopark P1 Girişi", Phone = "0 (312) 000 00 03" },
                new() { Name = "İzmir Adnan Menderes Havalimanı", City = "İzmir", Type = "Havalimanı", Code = "ADB", ServiceFee = 300, IsPopular = true, Address = "İç Hatlar Terminali, Geliş Salonu", Phone = "0 (232) 000 00 04" },
                new() { Name = "Antalya Havalimanı", City = "Antalya", Type = "Havalimanı", Code = "AYT", ServiceFee = 350, IsPopular = true, Address = "Dış Hatlar 1. Terminal, Geliş Katı", Phone = "0 (242) 000 00 05" },
                new() { Name = "Dalaman Havalimanı", City = "Muğla", Type = "Havalimanı", Code = "DLM", ServiceFee = 300, IsPopular = true, Address = "Dış Hatlar Geliş Katı", Phone = "0 (252) 000 00 06" },
                new() { Name = "Milas-Bodrum Havalimanı", City = "Muğla", Type = "Havalimanı", Code = "BJV", ServiceFee = 300, IsPopular = false, Address = "İç Hatlar Geliş Katı", Phone = "0 (252) 000 00 07" },
                new() { Name = "Trabzon Havalimanı", City = "Trabzon", Type = "Havalimanı", Code = "TZX", ServiceFee = 250, IsPopular = true, Address = "Geliş Katı, Çıkış Kapısı Karşısı", Phone = "0 (462) 000 00 08" },
                new() { Name = "Kapadokya Havalimanı", City = "Nevşehir", Type = "Havalimanı", Code = "NAV", ServiceFee = 250, IsPopular = false, Address = "Geliş Salonu", Phone = "0 (384) 000 00 09" },

                new() { Name = "İstanbul Kadıköy Ofisi", City = "İstanbul", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = true, Address = "Caferağa Mah. Moda Cad. No:12 Kadıköy", Phone = "0 (216) 000 00 10" },
                new() { Name = "İstanbul Beşiktaş Ofisi", City = "İstanbul", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = false, Address = "Sinanpaşa Mah. Barbaros Bulvarı No:45 Beşiktaş", Phone = "0 (212) 000 00 11" },
                new() { Name = "Ankara Kızılay Ofisi", City = "Ankara", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = true, Address = "Kızılay Mah. Atatürk Bulvarı No:101 Çankaya", Phone = "0 (312) 000 00 12" },
                new() { Name = "İzmir Alsancak Ofisi", City = "İzmir", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = true, Address = "Alsancak Mah. Kıbrıs Şehitleri Cad. No:30 Konak", Phone = "0 (232) 000 00 13" },
                new() { Name = "Antalya Lara Ofisi", City = "Antalya", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = true, Address = "Güzeloba Mah. Lara Cad. No:88 Muratpaşa", Phone = "0 (242) 000 00 14" },
                new() { Name = "Bursa Nilüfer Ofisi", City = "Bursa", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = true, Address = "Fethiye Mah. FSM Bulvarı No:150 Nilüfer", Phone = "0 (224) 000 00 15" },
                new() { Name = "Fethiye Karavan Merkezi", City = "Muğla", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = true, Address = "Foça Mah. Kordon Yolu No:7 Fethiye", Phone = "0 (252) 000 00 16" },
                new() { Name = "Göreme Karavan Noktası", City = "Nevşehir", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = false, Address = "Göreme Kasabası, Müze Yolu No:3", Phone = "0 (384) 000 00 17" },
                new() { Name = "Eskişehir Tepebaşı Ofisi", City = "Eskişehir", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = false, Address = "Hoşnudiye Mah. İsmet İnönü Cad. No:20", Phone = "0 (222) 000 00 18" },
                new() { Name = "Trabzon Meydan Ofisi", City = "Trabzon", Type = "Şehir Ofisi", ServiceFee = 0, IsPopular = false, Address = "Kemerkaya Mah. Meydan Parkı Karşısı No:5 Ortahisar", Phone = "0 (462) 000 00 19" }
            };
            db.Locations.AddRange(locations);

            var cityCodes = new Dictionary<string, string>
            {
                ["İstanbul"] = "34", ["Ankara"] = "06", ["İzmir"] = "35", ["Antalya"] = "07", ["Muğla"] = "48",
                ["Trabzon"] = "61", ["Nevşehir"] = "50", ["Bursa"] = "16", ["Eskişehir"] = "26"
            };
            var caravanSpots = locations.Where(l => l.Name.Contains("Karavan")).ToList();
            var normalSpots = locations.Where(l => !l.Name.Contains("Karavan")).ToList();
            const string letters = "ABCDEFGHJKLMNPRSTUVYZ";
            for (var i = 0; i < cars.Count; i++)
            {
                var car = cars[i];
                var isCaravan = car.Category?.Slug == "karavan";
                var loc = isCaravan ? caravanSpots[i % caravanSpots.Count] : normalSpots[(i * 7) % normalSpots.Count];
                car.CurrentLocation = loc;
                var l1 = letters[(i * 5) % letters.Length];
                var l2 = letters[(i * 11 + 3) % letters.Length];
                var l3 = letters[(i * 13 + 7) % letters.Length];
                var lettersPart = i % 3 == 0 ? $"{l1}{l2}" : $"{l1}{l2}{l3}";
                var number = i % 3 == 0 ? (1000 + (i * 379) % 8999).ToString() : (100 + (i * 97) % 899).ToString();
                car.Plate = $"{cityCodes[loc.City]} {lettersPart} {number}";
                car.Mileage = 4500 + (i * 7919) % 86000;
            }
            db.Cars.AddRange(cars);
            db.SaveChanges();

            var demoUser = db.Users.FirstOrDefault(u => u.Email == "demo@adimakil.com");
            var memberUser = db.Users.FirstOrDefault(u => u.Email == "elif@ornek.com");
            var rnd = new Random(2025);
            var samples = new (int car, int pick, int ret, int startOffset, int days, int age, ReservationStatus status, string name)[]
            {
                (1, 0, 0, -20, 4, 34, ReservationStatus.Completed, "Ayşe Yılmaz"),
                (8, 4, 13, -12, 7, 29, ReservationStatus.Completed, "Mehmet Demir"),
                (23, 2, 11, -3, 6, 41, ReservationStatus.Active, "Zeynep Kaya"),
                (31, 5, 15, -1, 10, 38, ReservationStatus.Active, "Emre Şahin"),
                (19, 0, 9, 2, 3, 30, ReservationStatus.Confirmed, "Demo Kullanıcı"),
                (15, 3, 3, 5, 5, 27, ReservationStatus.Confirmed, "Elif Çelik"),
                (2, 1, 1, 7, 2, 22, ReservationStatus.Pending, "Can Arslan"),
                (33, 15, 15, 14, 8, 45, ReservationStatus.Pending, "Selin Aydın"),
                (24, 7, 7, 9, 4, 33, ReservationStatus.Pending, "Burak Koç"),
                (10, 2, 2, -8, 3, 26, ReservationStatus.Cancelled, "Deniz Öztürk"),
                (12, 9, 10, -6, 4, 36, ReservationStatus.Active, "Okan Yıldız"),
                (5, 2, 11, -40, 5, 31, ReservationStatus.Completed, "Merve Aksoy"),
                (16, 4, 13, -55, 8, 44, ReservationStatus.Completed, "Hakan Er"),
                (20, 0, 0, -70, 3, 39, ReservationStatus.Completed, "Selim Tekin"),
                (27, 3, 12, -25, 6, 28, ReservationStatus.Completed, "Gizem Arı"),
                (32, 15, 15, -33, 7, 35, ReservationStatus.Completed, "Ozan Kılıç")
            };

            foreach (var s in samples)
            {
                var car = cars[s.car];
                var pick = locations[s.pick];
                var ret = locations[s.ret];
                var pickupDate = DateTime.Today.AddDays(s.startOffset).AddHours(10);
                var returnDate = pickupDate.AddDays(s.days);
                var days = PriceCalculator.GetDays(pickupDate, returnDate);
                var baseTotal = car.DailyPrice * days;
                var discount = Math.Round(baseTotal * PriceCalculator.GetDiscountRate(days) / 100m, 2);
                decimal extras = pick.ServiceFee + (ret.Id != pick.Id ? ret.ServiceFee + (ret.City != pick.City ? PriceCalculator.OneWayOtherCityFee : PriceCalculator.OneWaySameCityFee) : 0);
                if (s.age < 25) extras += PriceCalculator.YoungDriverDailyFee * days;
                bool insurance = rnd.Next(2) == 0;
                if (insurance) extras += PriceCalculator.FullInsuranceDaily * days;

                var isDemo = s.name == "Demo Kullanıcı";
                db.Reservations.Add(new Reservation
                {
                    Code = "AA-" + RandomCode(rnd),
                    CarId = car.Id,
                    PickupLocationId = pick.Id,
                    ReturnLocationId = ret.Id,
                    PickupDate = pickupDate,
                    ReturnDate = returnDate,
                    DriverAge = s.age,
                    FullName = s.name,
                    Email = isDemo ? "demo@adimakil.com" : SlugHelper.Create(s.name).Replace("-", ".") + "@ornek.com",
                    Phone = "0 (5" + rnd.Next(30, 60) + ") 000 00 " + rnd.Next(10, 99),
                    UserId = isDemo ? demoUser?.Id : null,
                    FullInsurance = insurance,
                    TotalDays = days,
                    DailyPrice = car.DailyPrice,
                    ExtrasTotal = extras,
                    TotalPrice = baseTotal - discount + extras,
                    Status = s.status,
                    CreatedAt = pickupDate.AddDays(-rnd.Next(2, 12))
                });
            }

            foreach (var s in samples.Where(x => x.status == ReservationStatus.Completed))
                cars[s.car].CurrentLocation = locations[s.ret];
            foreach (var s in samples.Where(x => x.status == ReservationStatus.Active))
                cars[s.car].CurrentLocation = locations[s.pick];

            var posts = BlogSeed.Posts();
            db.BlogPosts.AddRange(posts);
            db.SaveChanges();
            if (demoUser != null && memberUser != null && posts.Count >= 2)
            {
                db.BlogLikes.AddRange(
                    new BlogLike { BlogPostId = posts[0].Id, UserId = demoUser.Id, CreatedAt = DateTime.Now.AddDays(-2) },
                    new BlogLike { BlogPostId = posts[0].Id, UserId = memberUser.Id, CreatedAt = DateTime.Now.AddDays(-1) },
                    new BlogLike { BlogPostId = posts[1].Id, UserId = memberUser.Id, CreatedAt = DateTime.Now.AddHours(-5) });
                var c1 = new BlogComment { BlogPostId = posts[0].Id, UserId = memberUser.Id, Content = "Teslim alırken fotoğraf çekme önerisi altın değerinde, geçen yaz bir çizik yüzünden az kalsın depozitomu kaybediyordum.", CreatedAt = DateTime.Now.AddDays(-2) };
                var c2 = new BlogComment { BlogPostId = posts[0].Id, UserId = demoUser.Id, Content = "Depozitonun bloke olduğunu bilmiyordum, çok faydalı bir yazı olmuş. Teşekkürler!", CreatedAt = DateTime.Now.AddDays(-1) };
                db.BlogComments.AddRange(c1, c2);
                db.SaveChanges();
                db.BlogComments.Add(new BlogComment { BlogPostId = posts[0].Id, UserId = demoUser.Id, ParentId = c1.Id, Content = "Kesinlikle katılıyorum, ben de artık video bile çekiyorum. 📹", CreatedAt = DateTime.Now.AddHours(-20) });
            }

            db.ContactMessages.AddRange(
                new ContactMessage { FullName = "Kerem Yalçın", Email = "kerem@ornek.com", Subject = "Karavan ile evcil hayvan", Message = "Merhaba, Fethiye'den alacağımız karavana köpeğimizi de alabilir miyiz? Ek bir temizlik ücreti var mı?", CreatedAt = DateTime.Now.AddDays(-2) },
                new ContactMessage { FullName = "Ece Tunç", Email = "ece@ornek.com", Subject = "Kurumsal kiralama", Message = "Şirketimiz için 3 aylık 5 adet araç kiralamak istiyoruz. Kurumsal teklif alabilir miyiz?", CreatedAt = DateTime.Now.AddHours(-6) }
            );

            db.SaveChanges();
        }

        private static async Task SeedRolesAndUsersAsync(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            var roles = new[]
            {
                new AppRole(AppRoles.Admin, "Tüm yönetim paneli yetkileri"),
                new AppRole(AppRoles.Staff, "Ofis personeli: rezervasyon, araç takip ve raporlar"),
                new AppRole(AppRoles.Member, "Siteye üye olan müşteriler")
            };
            foreach (var role in roles)
                if (!await roleManager.RoleExistsAsync(role.Name!))
                    await roleManager.CreateAsync(role);

            var users = new (string FullName, string Email, string Phone, string Password, string Role)[]
            {
                ("AdımAkıl Yönetici", "admin@adimakil.com", "0 (500) 000 00 00", "Admin123!", AppRoles.Admin),
                ("Ofis Personeli", "personel@adimakil.com", "0 (500) 000 00 01", "Personel123!", AppRoles.Staff),
                ("Demo Kullanıcı", "demo@adimakil.com", "0 (555) 000 00 00", "Demo123!", AppRoles.Member),
                ("Elif Çelik", "elif@ornek.com", "0 (555) 000 00 01", "Elif123!", AppRoles.Member)
            };
            foreach (var u in users)
            {
                if (await userManager.FindByEmailAsync(u.Email) != null) continue;
                var user = new AppUser
                {
                    UserName = u.Email,
                    Email = u.Email,
                    EmailConfirmed = true,
                    FullName = u.FullName,
                    PhoneNumber = u.Phone,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                var result = await userManager.CreateAsync(user, u.Password);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, u.Role);
            }
        }

        public static string RandomCode(Random rnd)
        {
            const string chars = "ABCDEFGHJKLMNPRSTUVYZ23456789";
            return new string(Enumerable.Range(0, 6).Select(_ => chars[rnd.Next(chars.Length)]).ToArray());
        }
    }
}
