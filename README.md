# 🚗 AdımAkıl – Araç Kiralama Portalı

> "Akılsız başın cezasını ayaklar çekmesin!"

| | |
|---|---|
| **Ders** | İnternet Programcılığı I |
| **Dersin Hocası** | Abdulkadir Koçer |
| **Ödev** | Final Proje Ödevi |
| **Öğrenci** | Gülden Leyla Gökkaya – 20251129022 |
| **Konu** | Araç Kiralama Portalı (öğrenci no. son rakamı 2) |
| **Teknolojiler** | ASP.NET Core MVC (.NET 10), Entity Framework Core (Code-First), SQL Server, ASP.NET Core Identity, AutoMapper, SignalR, Bootstrap 5, AJAX (fetch / jQuery) |

## Uygulamanın Amacı

AdımAkıl, kullanıcıların havalimanı ve şehir ofislerinden online araç ve karavan kiralayabildiği bir web portalıdır. Kullanıcı alış ve dönüş yerini, tarihleri ve sürücü yaşını seçer, o tarihlerde müsait araçları görür ve tüm ücret kalemlerini önceden görerek rezervasyon yapar. Yönetici ve personel, yönetim panelinden filoyu **plaka ile anlık takip eder** (hangi araç nerede, kimde, ne zaman dönecek), rezervasyonları yönetir, **raporlar** alır; panele yeni rezervasyon / mesaj / yorum geldiğinde **SignalR** ile anında bildirim düşer.

## Yönergedeki İş Paketleri

| İş paketi | Projede karşılığı |
|---|---|
| Veritabanının tasarımı | 9 uygulama tablosu (Cars, Brands, Categories, Locations, Reservations, BlogPosts, BlogComments, BlogLikes, ContactMessages) + Identity tabloları (AspNetUsers, AspNetRoles, AspNetUserRoles …) |
| Model ve ViewModel'lerin oluşturulması | `Models/` (entity'ler) · `ViewModels/` (**her View için bir ViewModel – 49 View / 49 ViewModel**, tablo aşağıda) |
| Veritabanı bağlantısı ve Migration | `appsettings.json` (SQL Server LocalDB) · `Migrations/20261220120000_FinalInitialCreate.cs` · açılışta `Database.Migrate()` |
| Repository yapısı | `Repositories/GenericRepository.cs` + her tablo için özel repository; arama kriterleri `Repositories/Criteria/` |
| Yönetici (Admin) paneli | `Areas/Admin` – gösterge paneli, filo, araç takip, rezervasyon, rapor, lokasyon, marka, kategori, blog, yorum, mesaj, kullanıcı, rol |
| Cookie bazlı oturum ve yetkilendirme | ASP.NET Core Identity cookie'si (`ConfigureApplicationCookie`) + `[Authorize(Roles = ...)]` |
| AJAX | Anlık fiyat, ortalama ücret, araç filtreleme, rezervasyon sorgulama/iptal, iletişim formu, **blog beğeni / yorum / yanıt / silme**, **plaka ile araç bulma (otomatik tamamlama)**, araç transferi, panel işlemleri |
| Kullanıcı arayüzü ve sayfaları | Ana sayfa, araçlar, karavanlar, araç detayı + rezervasyon, lokasyonlar, blog, iletişim, üyelik, profil, şifre değiştirme, rezervasyonlarım |
| **Yönetici panelinde SignalR** | `Hubs/AdminHub.cs` + `Services/AdminNotifier.cs` + `wwwroot/js/admin.js` (canlı bildirim, canlı sayaçlar, çevrimiçi yöneticiler, panel içi duyuru) |
| **ASP.NET Identity üyelik sistemi** | `AppUser : IdentityUser<int>`, `AppRole : IdentityRole<int>`, `UserManager` / `SignInManager` / `RoleManager`, Türkçe hata mesajları |
| **Rol (yetki) yönetimi** | Admin › Roller (ekle/düzenle/sil) ve Admin › Kullanıcılar › Yetkiler (kullanıcıya rol atama). Roller: **Admin**, **Personel**, **Uye** |
| GitHub / YouTube | Aşağıdaki "Teslim" bölümüne bakınız |

## Final'de Yapılan Değişiklikler (hocanın istekleri)

### 1. Arama – Filtreleme – Raporlama ve "Hangi araç nerede?"
- Her araca **plaka** (benzersiz), **bulunduğu lokasyon** ve **kilometre** alanı eklendi.
- **Admin › Araç Nerede?** ekranı: plakayı yazmaya başladığınız anda (AJAX) eşleşen araçlar listelenir; tam plaka yazıldığında araç kartı otomatik açılır. Boşluk ve büyük/küçük harf fark etmez (`34abc123` = `34 ABC 123`).
  Kartta: aracın **şu an nerede olduğu** (hangi ofis/havalimanı otoparkı ya da hangi müşteride, nereye ve ne zaman dönecek), **iadesi gecikmişse uyarı**, sıradaki rezervasyon, son hareketler ve **başka ofise transfer** butonu bulunur.
- Aynı ekranda **lokasyon panosu**: her ofiste/havalimanında bekleyen araçlar ve yoldaki araçlar.
- Rezervasyon "Tamamlandı" yapıldığında aracın konumu otomatik olarak **dönüş lokasyonu** olur; bu yüzden konum bilgisi hep günceldir.
- Panelin üst çubuğunda her sayfadan kullanılabilen **hızlı plaka sorgu** kutusu vardır.
- **Filo listesi**: plaka/marka/model/renk araması; marka, kategori, lokasyon, durum (ofiste / kirada / gecikmiş / pasif) filtreleri ve sıralama.
- **Rezervasyon listesi**: kod, müşteri, e-posta, telefon veya **plaka** ile arama; durum sekmeleri, alış tarihi aralığı, lokasyon filtresi, sıralama, filtrelenen toplam tutar.
- **Raporlar**: tarih aralığı, lokasyon, kategori, marka, durum filtreleri; rezervasyon sayısı, ciro, kiralama günü, ortalamalar, **filo doluluk oranı**; lokasyon / ay / kategori / marka / durum kırılımları ve en çok kazandıran 10 araç (plaka ile). **Excel (CSV) indirme** ve **yazdırma** desteği.
- Sitede de araç listesine "**aracın bulunduğu il**" filtresi, kartlara ve detay sayfasına aracın bulunduğu nokta eklendi.

### 2. Mapping düzeltildi (AutoMapper)
- `Mapping/MapProfile.cs` içinde tüm **Entity ⇄ ViewModel** eşlemeleri tanımlandı; `Program.cs` içinde `AddAutoMapper(typeof(MapProfile))` ile kaydedildi.
- Controller'lar artık **View'a entity göndermez ve formdan entity almaz**:
  - Listeleme / detay: `_mapper.Map<List<XViewModel>>(repository.GetList())`
  - Ekleme: `_repository.Add(_mapper.Map<X>(viewModel))`
  - Güncelleme: `var entity = _repository.GetById(id); _mapper.Map(viewModel, entity); _repository.Update(entity);`
  - Filtreleme: filtre ViewModel'i → `_mapper.Map<XCriteria>(viewModel)` → repository sorgusu
- Formdan değiştirilmemesi gereken alanlar (Id, CreatedAt, ViewCount, navigation'lar…) profilde `Ignore()` ile korunur; eski "ProtectedProperties" çözümüne gerek kalmadı.

### 3. View sayısı = ViewModel sayısı, Controller'lar düzeltildi
- Her View'ın kendine ait tek bir ViewModel'i var: **49 View – 49 ViewModel** (tablo aşağıda). Hiçbir View `@model` olarak entity veya `List<Entity>` kullanmaz; `ViewBag` ile veri taşınmaz.
- Rezervasyon formu, blog kartı, yorum, yorum formu ve araç durum kartı gibi tekrar eden parçalar kendi ViewModel'leri olan partial view'lara ayrıldı.
- Liste ViewModel'lerindeki satırlar yine bu ViewModel'lerden oluşur (ör. `AdminCarListViewModel.Cars : List<CarStatusViewModel>`).

### 4. Blog'a beğeni, yorum vb.
- **Beğeni** (üye başına tek, AJAX ile aç/kapat, anlık sayaç) – `BlogLikes` tablosu.
- **Yorum + yanıt** (tek seviye), yorum sahibinin/yöneticinin **silmesi** – hepsi AJAX, sayfa yenilenmez – `BlogComments` tablosu.
- **Arama, etiket filtresi, sıralama** (en yeni, en çok okunan, en çok beğenilen, en çok yorumlanan) ve **sayfalama**.
- Okuma süresi, okunma / beğeni / yorum sayaçları, ilgili yazılar, en çok okunanlar, **paylaş** (WhatsApp, X, LinkedIn, bağlantı kopyala).
- Admin › **Yorumlar**: yorumları gizle/yayınla, sil, yazıya ve duruma göre filtrele. Yeni yorumlar panele SignalR ile bildirilir.

## Roller ve Yetkiler

| Rol | Yetki |
|---|---|
| **Admin** | Tüm yönetim paneli (filo ekle/düzenle/sil, lokasyon, marka, kategori, blog, yorum, mesaj, kullanıcı ve rol yönetimi) |
| **Personel** | Gösterge paneli, araç takip (plaka sorgu, transfer), filo listesi (sadece görüntüleme), rezervasyon durumu güncelleme, raporlar |
| **Uye** | Sitede rezervasyon, rezervasyonlarım, profil, şifre değiştirme, blog beğeni ve yorum |

## Çalıştırma

1. `AdimAkil.sln` dosyasını Visual Studio ile açın (Visual Studio 2026 / .NET 10 SDK, "ASP.NET ve web geliştirme" iş yükü – SQL Server LocalDB dahil).
2. NuGet paketleri ilk derlemede otomatik yüklenir (AutoMapper, Identity.EntityFrameworkCore, EF Core SqlServer/Tools).
3. **F5** ile çalıştırın. `AdimAkilFinalDb` veritabanı ilk açılışta migration ile oluşturulur; roller, kullanıcılar ve örnek veriler (36 araç plakalarıyla, 19 lokasyon, rezervasyonlar, blog beğeni/yorumları) otomatik eklenir.

> Vize sürümündeki `AdimAkilDb` veritabanına dokunulmaz; final sürümü Identity tablolarıyla yeni bir veritabanı (`AdimAkilFinalDb`) kullanır.
> Migration'ı elle çalıştırmak isterseniz: Package Manager Console › `Update-Database`.

## Demo Hesaplar

| Rol | E-posta | Şifre |
|---|---|---|
| Yönetici (Admin) | admin@adimakil.com | Admin123! |
| Personel | personel@adimakil.com | Personel123! |
| Üye | demo@adimakil.com | Demo123! |
| Üye | elif@ornek.com | Elif123! |

**Plaka sorgu denemesi:** Admin › Araç Nerede? ekranında örneğin `34`, `06` veya listede gördüğünüz bir plakayı yazın. Örnek verilerde iadesi gecikmiş bir araç da vardır (gösterge panelinde kırmızı uyarı).
**SignalR denemesi:** Bir tarayıcıda admin ile paneli açık tutun, başka bir tarayıcıda (veya gizli pencerede) sitede rezervasyon yapın / iletişim formu gönderin / blog'a yorum yazın → panelde bildirim ve sayaçlar anında güncellenir.

## Proje Yapısı

```
AdimAkil/
├─ Areas/Admin/Controllers   Dashboard, Cars (filo + takip), Reservations, Reports, Locations, Brands,
│                            Categories, Blog, Comments, Messages, Users, Roles
├─ Areas/Admin/Views         Yönetim paneli sayfaları (+ _CarStatus partial)
├─ Controllers               Home, Cars, Reservation, Account, Blog, Locations, Contact
├─ Data                      AppDbContext (IdentityDbContext), DbSeeder, BlogSeed
├─ Hubs                      AdminHub (SignalR)
├─ Mapping                   MapProfile (AutoMapper)
├─ Migrations                FinalInitialCreate + ModelSnapshot
├─ Models                    Entity sınıfları (AppUser, AppRole, Car, Reservation, BlogComment, BlogLike …)
├─ Repositories              GenericRepository + özel repository'ler, Criteria/ (arama kriterleri)
├─ Services                  PriceCalculator, FleetStatus + PlateHelper, AdminNotifier, AppClaimsPrincipalFactory,
│                            TurkishIdentityErrorDescriber, UserExtensions, SlugHelper, Lookups, Branding
├─ ViewModels                Her View için bir ViewModel (Admin/ alt klasöründe panel ViewModel'leri)
├─ Views                     Site sayfaları
└─ wwwroot                   css (site, admin), js (site, admin), lib (bootstrap, jquery, microsoft-signalr)
```

## View ⇄ ViewModel Eşleşmesi (49 / 49)

| # | View | ViewModel |
|---|---|---|
| 1 | `Areas/Admin/Views/Blog/Form.cshtml` | `BlogPostViewModel` |
| 2 | `Areas/Admin/Views/Blog/Index.cshtml` | `AdminBlogListViewModel` |
| 3 | `Areas/Admin/Views/Brands/Form.cshtml` | `BrandViewModel` |
| 4 | `Areas/Admin/Views/Brands/Index.cshtml` | `AdminBrandListViewModel` |
| 5 | `Areas/Admin/Views/Cars/Form.cshtml` | `CarFormViewModel` |
| 6 | `Areas/Admin/Views/Cars/Index.cshtml` | `AdminCarListViewModel` |
| 7 | `Areas/Admin/Views/Cars/Track.cshtml` | `AdminCarTrackViewModel` |
| 8 | `Areas/Admin/Views/Cars/_CarStatus.cshtml` | `CarStatusViewModel` |
| 9 | `Areas/Admin/Views/Categories/Form.cshtml` | `CategoryViewModel` |
| 10 | `Areas/Admin/Views/Categories/Index.cshtml` | `AdminCategoryListViewModel` |
| 11 | `Areas/Admin/Views/Comments/Index.cshtml` | `AdminCommentListViewModel` |
| 12 | `Areas/Admin/Views/Dashboard/Index.cshtml` | `AdminDashboardViewModel` |
| 13 | `Areas/Admin/Views/Locations/Form.cshtml` | `LocationViewModel` |
| 14 | `Areas/Admin/Views/Locations/Index.cshtml` | `AdminLocationListViewModel` |
| 15 | `Areas/Admin/Views/Messages/Index.cshtml` | `AdminMessageListViewModel` |
| 16 | `Areas/Admin/Views/Reports/Index.cshtml` | `AdminReportViewModel` |
| 17 | `Areas/Admin/Views/Reservations/Detail.cshtml` | `AdminReservationDetailViewModel` |
| 18 | `Areas/Admin/Views/Reservations/Index.cshtml` | `AdminReservationListViewModel` |
| 19 | `Areas/Admin/Views/Roles/Form.cshtml` | `RoleViewModel` |
| 20 | `Areas/Admin/Views/Roles/Index.cshtml` | `AdminRoleListViewModel` |
| 21 | `Areas/Admin/Views/Users/Index.cshtml` | `AdminUserListViewModel` |
| 22 | `Areas/Admin/Views/Users/Roles.cshtml` | `UserRolesViewModel` |
| 23 | `Views/Account/AccessDenied.cshtml` | `AccessDeniedViewModel` |
| 24 | `Views/Account/ChangePassword.cshtml` | `ChangePasswordViewModel` |
| 25 | `Views/Account/Login.cshtml` | `LoginViewModel` |
| 26 | `Views/Account/MyReservations.cshtml` | `MyReservationsViewModel` |
| 27 | `Views/Account/Profile.cshtml` | `ProfileViewModel` |
| 28 | `Views/Account/Register.cshtml` | `RegisterViewModel` |
| 29 | `Views/Blog/Detail.cshtml` | `BlogDetailViewModel` |
| 30 | `Views/Blog/Index.cshtml` | `BlogListViewModel` |
| 31 | `Views/Blog/_Comment.cshtml` | `BlogCommentViewModel` |
| 32 | `Views/Blog/_CommentForm.cshtml` | `BlogCommentCreateViewModel` |
| 33 | `Views/Cars/Detail.cshtml` | `CarDetailViewModel` |
| 34 | `Views/Cars/Index.cshtml` | `CarListViewModel` |
| 35 | `Views/Cars/_ReservationForm.cshtml` | `ReservationCreateViewModel` |
| 36 | `Views/Contact/Index.cshtml` | `ContactViewModel` |
| 37 | `Views/Home/About.cshtml` | `AboutViewModel` |
| 38 | `Views/Home/Index.cshtml` | `HomeViewModel` |
| 39 | `Views/Home/Privacy.cshtml` | `PrivacyViewModel` |
| 40 | `Views/Locations/Index.cshtml` | `LocationListViewModel` |
| 41 | `Views/Reservation/Check.cshtml` | `ReservationCheckViewModel` |
| 42 | `Views/Reservation/Success.cshtml` | `ReservationSuccessViewModel` |
| 43 | `Views/Shared/Error.cshtml` | `ErrorViewModel` |
| 44 | `Views/Shared/_BlogCard.cshtml` | `BlogCardViewModel` |
| 45 | `Views/Shared/_CarCard.cshtml` | `CarCardViewModel` |
| 46 | `Views/Shared/_CarGrid.cshtml` | `CarGridViewModel` |
| 47 | `Views/Shared/_CarVisual.cshtml` | `CarVisualViewModel` |
| 48 | `Views/Shared/_LocationOptions.cshtml` | `LocationOptionsViewModel` |
| 49 | `Views/Shared/_ReservationCard.cshtml` | `ReservationCardViewModel` |

*Sayım dışı bırakılanlar (model almayan altyapı dosyaları):* `_Layout`, `_AdminLayout`, `_ValidationScriptsPartial`, `_ViewImports`, `_ViewStart`.

## Teslim (GitHub + YouTube)

1. Güncel kodu GitHub deposuna gönderin (`git add . && git commit -m "Final: Identity, roller, SignalR, AutoMapper, araç takip, raporlar, blog beğeni/yorum" && git push`).
2. 5 dakikayı geçmeyen tanıtım videosu için önerilen akış:
   - **0:00–0:30** Proje tanıtımı, teknoloji listesi, klasör yapısı (Models / ViewModels / Mapping / Repositories).
   - **0:30–1:15** Site: arama formu → müsait araçlar (AJAX filtre, il filtresi) → araç detayı → anlık fiyat → rezervasyon.
   - **1:15–1:45** Üyelik (Identity): kayıt, giriş, profil, şifre değiştirme, rezervasyonlarım.
   - **1:45–2:30** Blog: arama/etiket/sıralama, beğeni, yorum + yanıt (AJAX).
   - **2:30–3:30** Panel: gösterge paneli, **Araç Nerede?** (plaka yaz → kart açılır, transfer), filo ve rezervasyon filtreleri, rezervasyonu "Tamamlandı" yapınca aracın konumunun değişmesi.
   - **3:30–4:00** Raporlar: filtreler, kırılımlar, Excel indirme, yazdırma.
   - **4:00–4:30** SignalR: iki tarayıcı ile yeni rezervasyonun panele anında düşmesi.
   - **4:30–5:00** Roller: Personel hesabıyla giriş (kısıtlı menü), Admin › Roller ve kullanıcıya rol atama; kodda MapProfile ve bir controller'dan kısa örnek.
