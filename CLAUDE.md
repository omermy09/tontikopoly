# Tontikopoly — Kalıcı Proje Yönergeleri

> **ZORUNLU İLK ADIM:** Her yeni oturumun ve her görevin **ilk eylemi `PROJE_DURUMU.md` dosyasını baştan sona okumaktır.** Bu dosya okunmadan hiçbir dosya oluşturulmaz, değiştirilmez veya silinmez; hiçbir komut çalıştırılmaz. Sıralama kesindir: **önce `PROJE_DURUMU.md`, sonra `CLAUDE.md`.** İkisi de okunmadan işe başlanamaz.
>
> **HER YENİ OTURUMDA VE HER GÖREVDEN ÖNCE MUTLAKA `CLAUDE.md` VE `PROJE_DURUMU.md` DOSYALARINI OKU. ONAY ALMADAN MİMARİ DEĞİŞİKLİĞİ YAPMA.**

## 1. Proje Nedir

Fiziksel Monopoly tahtasıyla masada oynanan oyunun **dijital bankacısı**. Tahta, piyon ve zar gerçektir. Uygulama oyunu çizmez; yalnızca şunları yönetir:

- Para ve bakiye hareketleri
- Tapu/emlak sahipliği, kira, ipotek, ev/konak
- Nasip ve Kamu Fonu kartları
- Kodes durumu
- İşlem geçmişi

Oyun tek paylaşılan cihazda (tablet/telefon/bilgisayar) oynanır. Online oda, sunucu, veritabanı ve çok oyunculu senkronizasyon **yoktur**.

## 2. Zorunlu Terminoloji

| Kavram | Zorunlu ad | Yasak |
|---|---|---|
| Para birimi | **Tontik Lirası (TL)** | dolar, USD, cash |
| Şans kartı | **Nasip** | şans, chance, luck card |
| Ortak havuz | **Kamu Fonu** | kasa, banka |
| Hapis | **Kodes** | hapis, jail |
| Faiz | **işlem ücreti / hizmet ücreti** | faiz, interest |

- "Faiz/interest" hiçbir metinde, değişkende veya yorumda geçmez.
- Para değerleri `int` TL'dir; kuruş yoktur.
- UI metinleri Türkçedir.
- Kart metinlerinde kareler **1'den** sayılır ("11. kare" = Kodes). Kodda kareler **0'dan** sayılır (`10` = Kodes). İkisi aynı karedir; hata değildir.

## 3. Hedef Mimari

```
src/
  TontikMonopoly.Core/   → Models + Data + Services (GameEngine)
  TontikMonopoly.Web/    → Blazor WebAssembly arayüzü
```

Kurallar:

- `Core` hiçbir UI teknolojisine bağımlı değildir: WPF, ASP.NET, Razor, tarayıcı API'si yok.
- `Web` yalnızca sunumu yapar; iş kuralı `Core` içindedir.
- `Data/GameData.cs` varsayılan tahta, kart, sabitler ve şablon sınırları için **tek doğruluk kaynağıdır**.
- Kullanıcı özelleştirmeleri `GameData`'yı değiştirmez: `GameTemplate` + `GameSettings` modelleri ve `Core/Services/TemplateRules.cs` (doğrulama/normalleştirme + JSON/yedekten şablon çıkarma) üzerinden yürür. Yapısal kimlikler (`Id`, `Type`, `Color`, `ActionType`, `TargetPosition`) her zaman `GameData`'dan korunur.
- Aktif oturumun tutarları `GameEngine.StartMoney / PassStartBonus / KodesFine / MirasMinTargetWealth` ve `GetCardSet(...)` üzerinden okunur; oturum sürerken şablon kilitlidir. Her `GameState` (dolayısıyla anılar ve oturum JSON'ları) kendi tahta kopyasını taşır; cihazın varsayılan şablonu IndexedDB `template-v1` anahtarında tutulur (`GameState.Version = "3.2"`, eski `state-v3` / v3.1 kayıtları geriye uyumludur).
- Sihirli sayı yazılmaz; `GameData` sabitine referans verilir.
- Sunucu, API, veritabanı eklenmez. Durum tarayıcıda (IndexedDB) tutulur; JSON dışa/içe aktarma desteklenir.
- Yeni klasör veya proje açmadan önce mevcut yapı kullanılır. Mimari değişiklik ancak kullanıcı onayıyla yapılır.

## 4. Oyun Kuralları (Klasik Monopoly)

- Varsayılan şablonda: 2–6 oyuncu, başlangıç **1500 TL**, başlangıçtan geçiş **+200 TL**, tahta 40 kare. Kurulum ekranındaki **Tahtayı Özelleştir** ile kare adları, fiyat/kiralar, vergi-bağış tutarları, kart metinleri/tutarları ve temel tutarlar değiştirilebilir; kare dizilimi, renk grubu üyelikleri ve kart eylem türleri korunur. Miras hedef alt sınırı her zaman `başlangıç parası + 100 TL`'dir.
- Başlangıç = 0, Kodes = 10, Kodese Gir = 30, Ücretsiz Otopark = 20.
- **Kodes:** 50 TL öde veya çift zar at veya çıkış kartı kullan; 3 tur sonunda zorunlu 50 TL. Üst üste 3 çift zar → Kodes.
- **İpotek:** bedelin %50'si; geri alımda +%10 işlem masrafı.
- **Yapı:** 4 ev + 1 konak; eşit inşa kuralı; tam renk setinde boş arsa kirası iki katı.
- **Vergiler:** Tellidede Mezarlığı 200 TL, Lüks Vergisi 100 TL. Ücretsiz Otopark'ta para verilmez.
- **Kartlar:** 16 Nasip + 16 Kamu Fonu. Deste bitince kullanılan kartlar karıştırılıp yeniden konur.
- **Açık artırma yok.** Satın almayan oyuncu mülkü Kamu Fonu'na bırakır.
- **Kamu Fonu'na satış:** Oyuncu kendi mülkünü Kamu Fonu'na satabilir; bedelin **%75'ini** alır. Mülk sahipsiz kalır. Ev/konak varsa önce satılmalı; ipotekli mülk satılamaz.
- **Nasip 6–7:** En yakın Uğrak Noktası'na gidilir; kira **1,5 kat** alınır, küsurat yukarı yuvarlanır.
- **Nasip 8:** En yakın Kamu Hizmeti'ne gidilir. Başkasının mülküyse yeniden zar atılır ve toplamın **10 katı** ödenir. Sahipsizse satın alma teklifi çıkar.
- Nasip 11 ve Kamu Fonu 5: Kodes'ten ücretsiz çıkış kartı.

## 5. Arayüz

- Oyuncular renkle değil **fotoğraf + isim** ile gösterilir: fotoğraf üstte, isim altta.
- Fotoğraf opsiyoneldir; yüklenmezse ismin baş harfi avatar olarak gösterilir.
- Fotoğraflar tarayıcıda saklanır; sunucuya gönderilmez.
- Mobil öncelikli, responsive tasarım. iOS Safari, Android Chrome ve Windows tarayıcılarında çalışır.
- Uygulama bir tahta çizici değil, **bankacı panelidir**. Tahta görünümü ancak kullanıcı isterse eklenir.
- Ses varsayılan olarak yoktur; hafif animasyonlar kullanılabilir. **Kullanıcının açık isteğiyle tek istisna:** oturum bitirilip kazanan seçildiğinde 2–6 sn rastgele gecikmeyle kısa kanvas konfetisi + kısık/kısa WebAudio kutlama ezgisi (`window.tontik.celebrate`; “Kazanan yok”ta çalışmaz).
- Sayı ve para biçimi her yerde **`tr-TR`**’dir (`1.500 TL`, `1,5 kat`); ortak kültür `GameData.TrCulture`, uygulama kültürü `Program.cs`’te ayarlanır.
- Tema: seçim yoksa `prefers-color-scheme`; oyun üst çubuğundaki **Açık / Koyu** düğmesi `localStorage["tontik-theme"]` + `<html data-theme>` ile kalıcıdır.
- PWA: `wwwroot/manifest.json`, `icon-192.png`, `icon-512.png`, `wwwroot/sw.js`; `deploy.yml` yayında tüm sıkıştırılmamış dosyaları ve içerik parmak izini `sw.js` yer tutucularına gömer (`__TONTIK_BUILD_ID__`, `/* __TONTIK_PRECACHE__ */`). Alt yol `/tontikopoly/` için tüm bağlar göreli/`document.baseURI`/`registration.scope` tabanlıdır.
- Canlı **Servet Tablosu** (`WealthCalculator.CalculateBoardStanding(players, properties, rules)`, `BoardWealthEntry`): **Miras'ta** hedef kontrolü ve kazanan seçimiyle birebir aynı `WealthCalculator.Calculate` net servetini (`Bakiye + Mülk %80 + Ev/Konak %125 − İpotek kaldırma`) gösterir; **Klasik ve Yıldırım'da** `Balance + Σ Property.Price` (tam tapu fiyatı) gösterir. Klasik/Yıldırım kazanan ekranı nakit göstermeye, Yıldırım bitiş tasfiyesi `%75/%50` ile çalışmaya devam eder.
- **Miras otomatik hedef bitişi:** Hedef kontrolü ve ilerleme çubuğu `WealthCalculator.Calculate` net servetini kullanır (`Bakiye + Mülk %80 + Ev/Konak %125 − İpotek kaldırma`). Bankacı turu kapattığında (`PassStart` / `GoToStart`) hedefi geçenler arasında en yüksek net servet `PendingFinish.AutoFinish = true` olur; `GameScreen` elle onay beklemeden `LiquidateAndEndSession` → anı kaydı + JSON indirme + `tontik.celebrate` yürütür ve **“X kazandı! Hedefe ulaştı”** duyurusunu gösterir (tepede tam eşitlikte tüm liderler ortak kazanır: **“X & Y kazandı! Hedefe ulaştı”**, `SessionMemory.WinnerAnnouncement`). Yıldırım `AutoFinish = false` kalır: son tur / eşitlik / uzatma onayı korunur.
- **Elle `Oturumu Bitir` kazanan seçimi:** Miras'ta seçenekler net serveti (yanında nakdi) gösterir ve en yüksek net servetli oyuncu önerilir (eşitlikte nakit fazlası, sonra `PlayerId`); Klasik ve Yıldırım'da seçenekler nakit bakiyesini gösterir (Klasik varsayılanı “Kazanan yok”). Oyun üst çubuğunda oturum kapatma tek düğmedir (**Oturumu Bitir**; ayrı “Yeni Oturum” düğmesi yok): kazanan seç → Bitir ve Kaydet → anı + JSON indirme → kurulum ekranına dönüş. Miras otomatik bitiş duyurusunda başlık ile net servet tutarı hem bitiş penceresinde hem kurulum kazanan bandında ayrı bloklar ve belirgin boşlukla gösterilir.
- Yapay zekâ bankacı varsayılan olarak harici API kullanmaz; kural motoru işlemleri yönetir ve günlükte açıklar.

## 6. Geliştirme Kuralları

- Her görevden önce **önce `PROJE_DURUMU.md`, sonra `CLAUDE.md`** okunur; bu sıra zorunludur ve atlanamaz.
- Onay alınmadan mimari değişiklik, dosya silme veya yeni teknoloji ekleme yapılmaz.
- Her önemli işlemden sonra `PROJE_DURUMU.md` güncellenir.
- Kod tesliminden önce: derleniyor mu, "faiz/kasa/chance" geçiyor mu, katman ihlali var mı, sihirli sayı var mı?
- WPF, TypeScript istemci ve ASP.NET API bu projede kullanılmaz; bunlar geçiş dönemi kalıntılarıdır ve onayla kaldırılır.
- Derleme: `dotnet build`
- Web çalıştırma: `dotnet run --project src/TontikMonopoly.Web`

## 7. Varsayılanlar (aksi söylenmedikçe)

- Arayüz teknolojisi: Blazor WebAssembly, statik hosting.
- Oyun modu: aynı cihazda sırayla.
- Fotoğraf: opsiyonel, baş harf yedeği, IndexedDB.
- Ses: varsayılan yok; yalnızca kullanıcı onaylı oturum sonu kazanan kutlaması (kısa/kısık ezgi + konfeti, 2–6 sn rastgele gecikme). Animasyon: hafif.
- AI bankacı: kural motoru + açıklamalı günlük; harici AI yok.
- Şehir/renk grupları: mevcut dağılım ve üyelikler korunur; adlar ve ekonomik değerler şablonla özelleştirilebilir.
- Kayıt: IndexedDB + JSON dışa/içe aktarma.
