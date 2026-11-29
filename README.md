# 🚗 AdımAkıl – Araç Kiralama Portalı

# AdımAkıl – Araç Kiralama Portalı

> "Akılsız başın cezasını ayaklar çekmesin!"

| | |
|---|---|
| **Ders** | İnternet Programcılığı I |
| **Dersin Hocası** | Abdulkadir Koçer |
| **Ödev** | Ara Sınav (Vize) Proje Ödevi |
| **Öğrenci** | Gülden Leyla Gökkaya – 20251129022 |
| **Konu** | Araç Kiralama Portalı |
| **Teknolojiler** | ASP.NET Core MVC (.NET 10), Entity Framework Core (Code-First), SQL Server, Bootstrap 5, AJAX |

## Uygulamanın Amacı

AdımAkıl, kullanıcıların havalimanı ve şehir ofislerinden online araç ve karavan kiralayabildiği bir web portalıdır. Kullanıcı alış ve dönüş yerini, tarihleri ve sürücü yaşını seçer, o tarihlerde müsait araçları görür ve tüm ücret kalemlerini önceden görerek rezervasyon yapar. Yönetici, yönetim panelinden filoyu, lokasyonları, rezervasyonları, blog içeriğini ve kullanıcıları yönetir.

## Vize Kapsamında Yapılanlar

- Veritabanı tasarımı (8 tablo: Cars, Brands, Categories, Locations, Reservations, Users, BlogPosts, ContactMessages)
- Model ve ViewModel'lerin oluşturulması
- SQL Server bağlantısı ve Code-First Migration işlemleri
- Generic Repository yapısı
- Yönetici (Admin) paneli tasarımı ve sayfaları
- Cookie bazlı oturum açma ve rol ile yetkilendirme
- AJAX kullanımı: anlık fiyat hesaplama, ortalama ücret hesaplama, araç filtreleme, rezervasyon sorgulama, iletişim formu, admin işlemleri

## Özellikler

- Nereden–nereye, tarih, sürücü yaşı, marka ve kategoriye göre araç arama
- Seçilen tarihlerde müsaitlik kontrolü ve yaşa uygun araç kontrolü
- Genç sürücü, tek yön, havalimanı ve ek hizmet ücretlerini gösteren şeffaf fiyat hesaplama
- Karavanlar için ayrı kategori
- Rezervasyon kodu ile durum sorgulama ve online iptal
- Üyelik sistemi, blog, iletişim, popüler iller ve havalimanları sayfaları

## Çalıştırma

1. `AdimAkil.sln` dosyasını Visual Studio 2026 ile açın.
2. **F5** ile çalıştırın. Veritabanı ilk açılışta otomatik oluşturulur ve örnek veriler eklenir.

Gereksinim: Visual Studio 2026, "ASP.NET ve web geliştirme" iş yükü (.NET 10 SDK ve SQL Server LocalDB dahil).

## Demo Hesaplar

| Rol | E-posta | Şifre |
|---|---|---|
| Yönetici | admin@adimakil.com | Admin123! |
| Üye | demo@adimakil.com | Demo123! |