using AdimAkil.Models;
using AdimAkil.Services;

namespace AdimAkil.Data
{
    public static class BlogSeed
    {
        private static BlogPost P(string title, string tag, string emoji, int daysAgo, string summary, string content) => new BlogPost
        {
            Title = title,
            Slug = SlugHelper.Create(title),
            Tag = tag,
            CoverEmoji = emoji,
            Summary = summary,
            Content = content,
            Author = "AdımAkıl Ekibi",
            CreatedAt = DateTime.Now.AddDays(-daysAgo),
            IsPublished = true,
            ViewCount = 40 + daysAgo * 7
        };

        public static List<BlogPost> Posts() => new()
        {
            P("İlk Kez Araç Kiralayacaklar İçin 7 Altın Kural", "Rehber", "🧭", 3,
              "Ehliyetten depozitoya, teslim fotoğrafından yakıt politikasına kadar ilk kiralamanızda bilmeniz gereken her şey.",
              @"<p>Araç kiralamak ilk seferde göz korkutabilir. Ama birkaç basit kurala dikkat ederseniz hem cebiniz hem de keyfiniz korunur. Sloganımızı hatırlayın: <strong>Akılsız başın cezasını ayaklar çekmesin!</strong></p>
<h4>1. Ehliyet yaşınızı kontrol edin</h4><p>Çoğu araç için en az 1-2 yıllık ehliyet istenir. Premium ve karavan sınıfında bu süre 3 yıla kadar çıkabilir.</p>
<h4>2. Depozito için kredi kartı hazırlayın</h4><p>Depozito bir ödeme değil, bloke işlemidir. Araç sorunsuz teslim edildiğinde kartınızdaki bloke kaldırılır.</p>
<h4>3. Teslim alırken fotoğraf çekin</h4><p>Aracın dört köşesini, jantları ve iç mekânı fotoğraflayın. Var olan çizikler teslim formuna işlensin.</p>
<h4>4. Yakıt politikasını sorun</h4><p>AdımAkıl'da araçlar dolu depo teslim edilir, dolu depo iade alınır. Böylece sürpriz yakıt ücreti çıkmaz.</p>
<h4>5. Kasko seviyesini bilin</h4><p>Standart sigorta ile tam kasko arasındaki farkı öğrenin. Uzun yolda tam kasko gönül rahatlığı sağlar.</p>
<h4>6. Genç sürücü ücretini hesaba katın</h4><p>25 yaş altı sürücüler için günlük ek ücret uygulanır. Fiyat hesaplayıcımız bunu otomatik gösterir.</p>
<h4>7. Rezervasyon kodunuzu saklayın</h4><p>Rezervasyon kodunuzla dilediğiniz an <em>Rezervasyon Sorgula</em> sayfasından durumunuzu kontrol edebilirsiniz.</p>"),

            P("Karavanla 7 Günde Ege ve Akdeniz Rotası", "Karavan", "🏕️", 9,
              "Fethiye'den başlayıp Kaş ve Olimpos'a uzanan, karavan dostu kamp alanlarıyla dolu bir haftalık rota önerisi.",
              @"<p>Karavan tatili, otel rezervasyonu derdi olmadan rotanızı her sabah yeniden çizebilmek demek. İşte ekibimizin favori 7 günlük rotası:</p>
<ul><li><strong>1. Gün – Fethiye:</strong> Karavanı Fethiye Karavan Merkezi'nden teslim alın, Çalış sahilinde gün batımını izleyin.</li>
<li><strong>2. Gün – Ölüdeniz &amp; Kabak:</strong> Dar yollarda yavaş ve dikkatli sürün; karavan geniş bir araçtır.</li>
<li><strong>3. Gün – Patara:</strong> Türkiye'nin en uzun kumsallarından birinde yüzün.</li>
<li><strong>4-5. Gün – Kaş:</strong> Kamp alanında iki gece; dalış ve tekne turu için ideal.</li>
<li><strong>6. Gün – Olimpos:</strong> Çıralı kamp alanları karavanlar için çok uygun.</li>
<li><strong>7. Gün – Dönüş:</strong> Temiz su tankını doldurup gri suyu boşaltarak teslim edin.</li></ul>
<p><em>İpucu:</em> Karavan uzunluğu ve yüksekliğini aklınızda tutun. Bazı köy yollarında ve otoparklarda yükseklik sınırı bulunur.</p>"),

            P("Elektrikli Araç Kiralarken Şarj Planı Nasıl Yapılır?", "Elektrikli", "⚡", 15,
              "Menzil kaygısını bitiren pratik bir plan: rota üstündeki hızlı şarj istasyonları, ideal şarj yüzdesi ve maliyet ipuçları.",
              @"<p>Elektrikli araç kiralamak her geçen gün daha popüler. Peki uzun yolda şarjı nasıl planlamalı?</p>
<p><strong>%20 – %80 kuralı:</strong> Hızlı şarj istasyonlarında bataryayı %80'e kadar doldurmak en verimli yöntemdir. Son %20 çok daha yavaş dolar.</p>
<p><strong>Rota uygulamaları:</strong> Yola çıkmadan önce şarj operatörlerinin uygulamalarını indirin ve üyeliğinizi oluşturun.</p>
<p><strong>Klima ve hız:</strong> 90 km/s yerine 120 km/s ile gitmek tüketimi belirgin şekilde artırır. Sakin sürüş = daha uzun menzil.</p>
<p>AdımAkıl'da elektrikli araçlar en az %80 şarjla teslim edilir. İadede de %70 ve üzeri şarj yeterlidir.</p>"),

            P("Havalimanından Araç Teslim Alırken Zaman Kazandıran İpuçları", "Rehber", "✈️", 22,
              "Uçuş numaranızı paylaşın, belgelerinizi hazır tutun, bankoda sıra beklemeyin. Havalimanı teslimatında bilmeniz gerekenler.",
              @"<p>Havalimanı teslimatları en çok tercih edilen hizmetimiz. Uçaktan iner inmez yola çıkmak için:</p>
<ol><li>Rezervasyon notuna <strong>uçuş numaranızı</strong> yazın; rötar olursa sizi bekleriz.</li>
<li>Ehliyet, kimlik ve depozito için kredi kartını el çantanızda tutun.</li>
<li>Havalimanı lokasyonlarında küçük bir hizmet bedeli olduğunu unutmayın; fiyat hesaplayıcımız bunu otomatik ekler.</li>
<li>Aracı farklı bir şehirde bırakacaksanız tek yön ücretini önceden görün.</li></ol>"),

            P("Genç Sürücü Ücreti Nedir, Neden Uygulanır?", "Bilgi", "🎓", 30,
              "25 yaş altındaki sürücüler için uygulanan ek ücretin nedenleri ve bu ücreti nasıl en aza indirebileceğiniz.",
              @"<p>Sigorta istatistiklerine göre deneyimi az olan sürücülerde hasar riski daha yüksektir. Bu nedenle kiralama şirketleri 25 yaş altına <strong>genç sürücü ücreti</strong> uygular.</p>
<p>AdımAkıl'da bu ücret günlük sabit bir tutardır ve rezervasyon ekranında açıkça gösterilir. Sürpriz yok!</p>
<p>Ayrıca bazı araçlar (premium, spor ve karavan sınıfı) için minimum yaş sınırı daha yüksektir. Sistemimiz yaşınıza uygun olmayan araçlarda sizi önceden uyarır. Çünkü <em>akılsız başın cezasını ayaklar çekmesin</em>.</p>")
        };
    }
}
