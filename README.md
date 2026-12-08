# Tontikopoly 🎲

Fiziksel Monopoly tahtasının yanında kullanılan **dijital bankacı, emlak defteri ve kart çektirici**.
Tahta, piyonlar ve zar masada kalır; para, tapu, kira, kart ve oyun özeti Tontikopoly'de yönetilir.

**Canlı uygulama:** [omermy09.github.io/tontikopoly](https://omermy09.github.io/tontikopoly/)

**Dil / Language:** [Türkçe](#türkçe) · [English](#english)

---

## Türkçe

### Tontikopoly nedir?

- **Kurulum ve üyelik yok:** Bağlantıyı telefon, tablet veya bilgisayar tarayıcısında açıp oynamaya başlarsınız. Masada tek bir cihaz yeterlidir.
- **Tahtayı değil hesabı tutar:** Uygulama zar atmaz, piyon hareket ettirmez ve Klasik modda sıra takip etmez. Bankacı işlemi birkaç dokunuşla kaydeder.
- **Özelleştirilebilir 40 kare:** Renk dağılımı ve kural yapısı klasik Monopoly düzenini korur. Hazır tahtayla oynayabilir veya bütün kareleri, kiraları ve kartları düzenleyip **kendi Tontikopoly'nizi** oluşturabilirsiniz.
- **Cihazda saklanır, sunucu yoktur:** Bakiyeler, tapular, fotoğraflar ve anılar yalnızca kullandığınız tarayıcıda tutulur; hiçbir fotoğraf veya veri bir sunucuya gönderilmez.

### Hızlı başlangıç

1. [Canlı uygulamayı](https://omermy09.github.io/tontikopoly/) açın.
2. **Oyun modunu** seçin (Klasik · Yıldırım · Miras). Kendi tahtanızı kurmak isterseniz **Tahtayı Özelleştir**'e dokunun.
3. **2–6 oyuncu** ekleyin. İsterseniz her oyuncu için kamerayla fotoğraf çekin veya galeriden seçin (fotoğraf eklemezseniz ismin baş harfi kullanılır).
4. **Oturumu Başlat**'a dokunun. Yıldırım ve Miras'ta **ilk sıradaki oyuncu bankacıdır** ve tur sayacını ilerletir.
5. Oyun boyunca beş sekmeyi kullanın: **Oyuncular · Emlak · Kartlar · Günlük · Geçmiş**.
6. Oyun bitince üst çubuktaki tek kapatma düğmesi olan **Oturumu Bitir**'e deyin: kazananı seçip **Bitir ve Kaydet** dediğinizde özet Geçmiş'e kaydedilir, o günün **anı dosyası (JSON)** cihazınıza indirilir ve kurulum ekranına dönülür. **Miras'ta** hedefe ulaşılan turun sonunda kazanan otomatik ilan edilir ve oturum elle bitirmeye gerek kalmadan aynı şekilde kaydedilip kapanır. Bir kazanan belirlendiyse 2–6 saniye arası rastgele gecikmeyle kısa bir konfeti ve kısık, kısa bir kutlama sesi çalar (“Kazanan yok” seçilirse kutlama yapılmaz).

### Kendi Tontikopoly'nizi yapın

Kurulum ekranındaki **Tahta Şablonu** bölümünden **Tahtayı Özelleştir**'i açın:

- **Adlar:** 40 karenin tamamının adını listeden doğrudan değiştirin (mahalle, şehir, okul, aile veya arkadaş grubunuzun mekânları).
- **Fiyat ve kiralar:** Her satırdaki **Detay** düğmesiyle arsa fiyatı, ev/konak maliyeti, boş arsa / tam set / 1–4 ev / konak kiralarını; Uğrak Noktası fiyat ve 1–4 kiralarını; Kamu Hizmeti fiyat ve zar çarpanlarını; bağış/vergi karesi tutarlarını ve kare renk etiketini düzenleyin.
- **Kartlar:** **16 Nasip + 16 Kamu Fonu** kartının başlığını, masada okunan metnini ve para / ev-konak tutarlarını değiştirin.
- **Genel ayarlar:** Tahta adını, **başlangıç parasını** (100–100.000 TL), **Başlangıç geçiş bonusunu** (0–10.000 TL) ve **Kodes çıkış bedelini** (0–10.000 TL) belirleyin. *Başlangıca İlerle* kartları tutarı 200 TL'de bırakılmışsa geçiş bonusuyla otomatik eşitlenir; Miras hedefi her zaman en az başlangıç parası + 100 TL olur.
- **Korunan yapı:** 40 kare dizilimi, renk grubu üyelikleri, kart eylem türleri, eşit inşa (4 ev + 1 konak), ipotek %50 / kaldırma +%10 hizmet ücreti ve Kamu Fonu satış oranları sabittir; böylece kendi tahtanızda bütün kurallar tutarlı çalışır.
- **Kayıt ve geri dönüş:** **Kaydet ve Uygula** şablonu bu cihaza kaydeder; yeni oturumlarda da açılır. Tek bir kareyi/kartı veya tümünü **Varsayılana Dön** ile sıfırlayabilirsiniz. Oyun ortasında kira ve tapular değişmesin diye başlamış oturumda şablon kilitlidir; devam eden oyunlar ve Geçmiş'teki anılar kendi tahta kopyalarını korur.
- **Paylaşım:** **Şablonu İndir** yalnızca tahtayı içeren bir JSON üretir (oyuncu bakiyesi içermez). **Şablon Yükle** bu dosyayı — hatta bir arkadaşınızın oturum JSON yedeğini — okuyup tahtasını alır.

### Oyun modları

| Mod | Amaç | Varsayılan ayar | Nasıl biter? |
|---|---|---|---|
| **Klasik** | Süre veya hedef baskısı olmadan standart oyun | Hedefsiz | Bankacı **Oturumu Bitir** ile kazananı seçtiğinde |
| **Yıldırım** | Kısa ve tempolu oyun; herkes eşit sayıda oynar | **15 tur** (hazır: 10 / 15 / 20, serbest: 2–99) | Son turun ardından tüm varlıklar sayılır; **en yüksek net servet** kazanır |
| **Miras** | Hedef servete ilk ulaşan değil, tur sonunda önde olan kazanır | **3.000 TL** net servet (hazır: 2.500 / 3.000 / 4.000, serbest: başlangıç + 100 TL'den 500.000 TL'ye kadar) | Hedef aşıldığı turun sonunda, hedefi geçenler arasında **en yüksek net servet** otomatik kazanır (eşitlikte ortak kazanan) ve oturum kendiliğinden anılara kaydedilip biter |

**Tur sayacı nasıl işler? (Yıldırım ve Miras)**
- İlk sıradaki bankacı oyuncu Başlangıçtan geçtiğinde kendi kartındaki **“Başlangıç Geçişi +200 TL · Turu İlerlet”** (son turda **“· Turu Bitir”**) düğmesine basar. +200 TL eklenir ve tur bir artar.
- Diğer oyuncuların geçiş düğmesi veya hızlı `+200` düğmesi yalnızca para ekler; turu ilerletmez. Bankacının uyguladığı *“Başlangıç Noktasına İlerle”* kartı da turu ilerletir.
- Yanlışlıkla basılırsa üst şeritteki (veya bitiş ekranındaki) **“↶ Geçişi Geri Al”** ile para ve tur birlikte geri alınır.

**Net servet ve tasfiye**
- Formül: **Net Servet = Bakiye + Mülk değeri + Ev/Konak değeri − İpotek kaldırma bedeli** (küsuratlar yukarı yuvarlanır).
- **Yıldırım:** Mülkler **%75**, ev/konaklar **%50** değerinde sayılır (oyundaki satış değeri).
- **Miras:** Mülkler **%80**, ev/konaklar inşa bedelinin **%125'i** değerinde sayılır; böylece ev kurmak ödüllendirilir. Miras'ta Kamu Fonu'na mülk satışı da **%80**'dir. Sonsuz kur–sat kazancı olmaması için oyun içindeki ev/konak satış iadesi her modda **%50** kalır.
- Hedef tur ortasında aşılsa bile Miras **tur sonuna kadar sürer**; son hamlede hedefin altına düşen oyuncu o tur kazanamaz.
- **Miras otomatik bitiş:** Bankacı turu kapattığında hedefe ulaşanlar arasında en yüksek net servet belirlenir; ekranda **“X kazandı! Hedefe ulaştı”** başlığı ile altındaki **En yüksek net servet: N TL** satırı ayrı bloklar ve boşlukla gösterilir, varlıklar tasfiye edilip oturum kazanan kaydıyla anılara eklenir, anı JSON'u indirilir ve konfeti + ses kutlaması başlar (elle bitirme tıklaması gerekmez). Kurulum ekranına dönüldüğünde kazanan bandında da başlık ile tutar/tur özeti ayrı satırlarda yer alır. En yüksek net servette tam eşitlik varsa **“X & Y kazandı! Hedefe ulaştı”** ile ortak kazananlar kaydedilir. Sayfa bu sırada yenilenirse bekleyen karar `GameState` içinde korunduğu için kayıt kaldığı yerden tamamlanır.
- **Yıldırım'da eşitlik:** Tepede eşitlik varsa **“1 Tur Daha Devam”** (uzatmada her tur sonunda tek lider kazanır) veya **“Beraberlikle Tasfiye Et ve Bitir”** seçilebilir. Bitiş ekranında ve Geçmiş'te herkesin servet dökümü açık bir tabloyla gösterilir.
- **Elle bitirirken kazanan seçimi:** **Oturumu Bitir** penceresi Miras'ta her oyuncunun **net servetini** (yanında nakdiyle) gösterir ve en yüksek net servetli oyuncuyu **önerilen kazanan** olarak seçili getirir (eşitlikte nakit fazlası, sonra oturma sırası). **Klasik** ve **Yıldırım**'da seçenekler önceki gibi **nakit** bakiyesini gösterir; Klasik'te varsayılan “Kazanan yok”tur. Elle bitiş varlıkları tasfiye etmez.

### Monopoly kuralları (kısa ve sade)

Aşağıdaki ad ve tutarlar **varsayılan şablonun** değerleridir; şablonu özelleştirdiyseniz Emlak ve Kartlar ekranlarında kendi değerleriniz görünür.

- **Başlangıç:** 2–6 oyuncu, kişi başı **1.500 TL** başlangıç parası. Başlangıçtan her geçiş **+200 TL**.
- **Mülk satın alma:** Sahipsiz bir mülke gelen oyuncu tapu bedelini ödeyerek satın alabilir. Almazsa mülk Kamu Fonu'nda sahipsiz kalır; **açık artırma yapılmaz**.
- **Kira:**
  - **Arsalar:** Üzerinde yapı yoksa boş arsa kirası; ev ve konak varsa tapudaki kademe kirası alınır. Aynı renk grubunun tamamına sahipseniz **boş arsa kirası iki katıdır** (setteki başka bir mülk ipotekli olsa da ipoteksiz boş arsalar iki kat alır; ipotekli mülkün kendisi kira getirmez).
  - **Uğrak Noktaları (4 adet):** Sahip olunan ipoteksiz Uğrak Noktası sayısına göre **25 / 50 / 100 / 200 TL**.
  - **Kamu Hizmetleri (2 adet):** Atılan zar toplamının **4 katı** (tek hizmet sahibiyse) veya **10 katı** (iki hizmet de aynı oyuncudaysa).
- **Ev ve konak:** Renk setinin tamamı sizde ve ipoteksiz olmalıdır. En fazla **4 ev + 1 konak** kurulur. **Eşit inşa ve eşit satış** uygulanır: bir gruptaki arsalar arasındaki yapı farkı en fazla 1 olmalıdır (uygulama kural dışı işlemde uyarır, bankacı isterse onaylayabilir). Ev/konak satıldığında kademe başına inşa bedelinin **%50'si** geri ödenir.
- **İpotek:** İhtiyaç anında mülk ipotek edilip tapu bedelinin **%50'si** alınır. İpotekli mülk kira getirmez. Sette ev/konak varken o setten mülk ipotek edilemez; önce yapılar satılır. İpoteği kaldırırken ipotek bedeline **%10 işlem ücreti** eklenir.
- **Kamu Fonu'na satış:** Üzerinde yapı olmayan ve ipoteksiz bir mülk, Klasik ve Yıldırım'da bedelin **%75'i** (Miras'ta **%80'i**) karşılığında Kamu Fonu'na satılabilir; mülk yeniden sahipsiz olur.
- **Kodes:** *Kodes'e Gir* karesine gelmek, üst üste **3 kez çift zar** atmak veya ilgili kartı çekmek Kodes'e gönderir. Çıkmak için **50 TL ödenir**, **çift zar** denenir (3 denemede çıkılamazsa 50 TL ödenir) ya da **Kodes çıkış kartı** kullanılır. Oyunda toplam **2 çıkış kartı** vardır ve yalnızca Kodes'teyken kullanılabilir.
- **Nasip ve Kamu Fonu kartları:** Uygulamada **16 Nasip + 16 Kamu Fonu** kartı bulunur; deste bitince kartlar karıştırılıp yenilenir. Para, Kodes veya çıkış kartı sonuçlarını bankacı **Uygula** düğmesiyle işler; yalnızca hareket isteyen kartlar masada oynanır.
  - **Nasip 6–7:** En yakın Uğrak Noktası'na gidilir; sahibi varsa kira **1,5 kat** ödenir (küsurat yukarı yuvarlanır).
  - **Nasip 8:** En yakın Kamu Hizmeti'ne gidilir; başkasının mülküyse yeniden zar atılıp toplamın **10 katı** ödenir.
  - **Nasip 11 ve Kamu Fonu 5:** Kodes'ten ücretsiz çıkış kartı verir.
- **Vergiler ve otopark:** *Tellidede Mezarlığı* **200 TL**, *Lüks Vergisi* **100 TL** ödetir. **Ücretsiz Otopark'ta para birikmez ve ödeme yapılmaz.**
- **İflas:** Bakiye eksiye düşerse uygulama yalnızca uyarı verir. İflas kararı ve işaretlemesi bankacıya aittir; mülkler kendiliğinden silinmez veya devredilmez.

### Uygulamanın özellikleri

- **Tahta düzenleyici:** Arama, kare türü filtreleri ve “Yalnızca değiştirilenler” görünümü; satır içi hızlı ad düzenleme; ipotek / ipotek kaldırma / Kamu Fonu satış tutarlarının canlı özeti; taslak olarak JSON indirme ve kaydetmeden vazgeçme.
- **Oyuncular sekmesi:** Fotoğraf veya baş harf avatarı, isim düzenleme, hızlı tutarlar (`+10`…`+500`), açıklamalı serbest ekleme/ödeme, oyuncular arası transfer, Kodes ve çıkış kartı düğmeleri, iflas işareti ve modlu oyunlarda **canlı net servet**.
- **Emlak sekmesi:** Renk gruplarına ayrılmış 40 kare, tüm oyuncuların sahip olduğu toplam mülkü gösteren **`Sahipli mülk: 0 / 40`** sayacı, mülk detay penceresi, sahiplik atama (isteğe bağlı bedel düşümü), ev/konak kurma–satma, ipotek işlemleri ve Kamu Fonu'na satış. **Kira hesaplayıcı** normal kirayı, Nasip 1,5 katı ve Nasip 10 katını hesaplar; **Hesapla → Öde** ile tutar sahibe aktarılır.
- **Servet Tablosu:** Oyun ekranında sekmelerin üstünde, her işlemde canlı güncellenen azalan tablo. **Miras'ta** kazanan seçme ekranı ve hedefe ulaşma kontrolüyle **birebir aynı net serveti** gösterir: **Toplam = Nakit + Mülk (%80) + Ev/Konak (%125) − İpotek kaldırma**. **Klasik ve Yıldırım'da** **Toplam = Nakit + sahip olunan mülklerin tam tapu fiyatı (`Price`)** gösterilir; Klasik/Yıldırım kazanan ekranının nakit göstermesi ve Yıldırım'ın `%75/%50` tasfiyesi değişmez.
- **Kartlar sekmesi:** Kalan kart sayacı, açık kart önizlemesi ve kime uygulanacağı seçimi. Uygulanmamış bir kart açıkken yeni kart çekilemez; bir kart uygulaması geri alınırsa kart panele geri döner.
- **Günlük sekmesi:** Tüm işlemler saat, tür ve tutarla listelenir. **Son 2 işlem** geri alınabilir; geri alma eski kayıtları silmez, günlüğün altına “Geri alındı” satırı ekler.
- **Geçmiş sekmesi:** Biten oturumların kazananları, o günkü oyuncu fotoğrafları, final bakiyeleri, varsa tasfiye dökümü ve tasfiye öncesi mülk özeti ile tam günlüğü saklanır. Anılar tek tek veya topluca JSON olarak dışa/içe aktarılabilir.
- **Fotoğraf akışı:** 10 MB'a kadar seçilen fotoğraflar tarayıcıda avatar boyutuna (en uzun kenar 512 px JPEG) küçültülür. Yeni oturumda önceki fotoğraflar korunabilir, tek tek yenilenebilir veya temizlenebilir; anılardaki kopya sonradan değişmez.
- **Otomatik kayıt ve yedek hatırlatıcısı:** Oyun durumu, fotoğraflar ve anılar tarayıcı depolamasında (IndexedDB) otomatik saklanır; sayfa yenilense bile kaldığı yerden sürer. **Kalıcı Yap** düğmesi tarayıcının otomatik veri temizlemesini önlemeye yardımcı olur; yine de cihaz değişimi veya tarayıcı verisi silinmesine karşı **Dışa Aktar** ile JSON yedeği almanız önerilir. Cihazlar arasında kendiliğinden eşitleme yoktur.
- **Açık/koyu tema ve `tr-TR` sayılar:** Telefon, tablet ve masaüstü ekranlara uyumludur. Seçim yapılmadıkça sistemin açık/koyu tercihi izlenir; oyun ekranının üstündeki küçük **Açık / Koyu** düğmesi seçimi bu tarayıcıda saklar. Tüm para ve ondalık metinler `tr-TR` biçimindedir (`1.500 TL`, `1,5 kat`).
- **PWA · Ana ekrana ekle ve çevrimdışı açılış:** `manifest.json` (192 ve 512 px ikonlar, `#0f766e` tema rengi, `standalone`) ve yayımlanan tüm dosyaları önbelleğe alan servis çalışanı (`sw.js`) sayesinde ilk çevrimiçi yüklemenin ardından site internet olmadan açılır; mobilde **Ana ekrana ekle** tarayıcı çubuğu olmadan tam ekran uygulama gibi çalışır.

### Teknik bilgiler

- **Altyapı:** .NET 10 ve Blazor WebAssembly (harici arayüz kütüphanesi yok).
- **Yapı:** `src/TontikMonopoly.Core` saf C# kural motoru ve veri tanımlarını (`Data/GameData.cs` tek doğruluk kaynağı), `src/TontikMonopoly.Web` arayüzü ve tarayıcı depolamasını içerir.
- **Yerelde çalıştırma:**
  ```bash
  dotnet build TontikMonopoly.sln
  dotnet run --project src/TontikMonopoly.Web
  ```
- **Yayın:** `main` dalına gönderilen değişiklikler GitHub Actions ile derlenip GitHub Pages'e yayımlanır; stil dosyası her yayında içerik parmak iziyle yenilenir ve servis çalışanının tam önbellek listesi + sürüm kimliği yine içerik parmak iziyle üretilir.

---

## English

### What is Tontikopoly?

- **A companion for your physical Monopoly board:** The board, tokens, and dice stay on the table; Tontikopoly keeps track of balances, title deeds, rent, cards, and session summaries.
- **No install or sign-up:** Open the [live app](https://omermy09.github.io/tontikopoly/) in a phone, tablet, or computer browser. One shared device is enough for the whole table.
- **Customizable 40-space board:** The color layout and rules follow classic Monopoly. Play the ready-made board or edit every space, rent, and card to build **your own Tontikopoly**.
- **Private by design:** There is no backend server. Game state, photos, and memories stay in your browser's local storage.

### Quick start

1. Open [omermy09.github.io/tontikopoly](https://omermy09.github.io/tontikopoly/).
2. Pick a **game mode** (Klasik / Yıldırım / Miras). To build your own board first, tap **Tahtayı Özelleştir** (Customize Board).
3. Add **2–6 players**. Optionally take a camera photo or pick one from the gallery; otherwise an initial avatar is used.
4. Tap **Oturumu Başlat** (Start Session). In Yıldırım and Miras, the **first player is the banker** who advances the round counter.
5. Use the five tabs during play: **Oyuncular** (Players) · **Emlak** (Properties) · **Kartlar** (Cards) · **Günlük** (Log) · **Geçmiş** (Memories).
6. When the game ends, tap **Oturumu Bitir** (End Session)—the single close button in the header—pick a winner and tap **Bitir ve Kaydet**: the summary is saved to Memories, a **memory JSON file** downloads to your device, and the app returns to the setup screen. In **Miras**, reaching the target at round end declares the winner and finishes/saves the session automatically with no manual end tap. Once a winner is determined, a short confetti burst and a brief, gentle celebration chime fire after a random 2–6 second delay (no celebration when “Kazanan yok” / no winner is selected).

> **UI note:** The app interface is in Turkish; the button names above match what you see on screen.

### Build your own Tontikopoly

Open **Tahta Şablonu → Tahtayı Özelleştir** (Board Template → Customize) on the setup screen:

- **Names:** Rename all 40 spaces right in the list—your own neighborhood, city, campus, or inside jokes.
- **Prices & rents:** Expand any row to edit street price, house/konak cost, empty-lot / full-set / 1–4 house / konak rents, Uğrak Noktası price and 1–4 stop rents, Kamu Hizmeti price and dice multipliers, fee-space amounts, and color labels.
- **Cards:** Edit the title, table-facing text, and money / per-building amounts of all **16 Nasip + 16 Kamu Fonu** cards.
- **General settings:** Set the board name, **starting money** (100–100,000 TL), **Start pass bonus** (0–10,000 TL), and **Kodes exit fee** (0–10,000 TL). Go-to-Start cards left at 200 TL automatically follow the pass bonus; the Miras target minimum is always starting money + 100 TL.
- **Protected structure:** The 40-space layout, color-group membership, card action types, even building (4 houses + 1 konak), 50% mortgage / +10% lift service fee, and Kamu Fonu sale percentages stay fixed so every custom board remains rule-consistent.
- **Saving & reset:** **Kaydet ve Uygula** (Save & Apply) stores the template on this device for future sessions. Reset a single space/card or everything back to default. Templates lock once a session starts so mid-game deeds and rents never shift; active games and saved memories keep their own board snapshot.
- **Sharing:** **Şablonu İndir** downloads a board-only JSON (no player balances). **Şablon Yükle** accepts that file—or even a friend's session JSON backup—and extracts its board.

### Game modes

| Mode | Goal | Default setting | How it ends |
|---|---|---|---|
| **Klasik** (Classic) | Unhurried standard Monopoly | No limit | When the banker ends the session and picks a winner |
| **Yıldırım** (Lightning) | Short, brisk game where everyone plays the same number of turns | **15 rounds** (presets: 10 / 15 / 20, custom: 2–99) | After the final round, all assets are valued and **highest net wealth** wins |
| **Miras** (Inheritance) | Race toward a target net worth, checked at round end | **3,000 TL** net wealth (presets: 2,500 / 3,000 / 4,000, custom: starting money + 100 TL up to 500,000 TL) | At the end of a round, among players at or above target, **highest net wealth** wins **automatically** (ties share the win) and the session is saved and closed without a manual finish tap |

**How the round counter works (Yıldırım & Miras)**
- When the banker (first player) passes Start, they tap **“Başlangıç Geçişi +200 TL · Turu İlerlet”** (**“· Turu Bitir”** on the closing round) on their own card. It adds +200 TL and advances the round by one.
- Other players' pass-start buttons and quick `+200` buttons only add money; they do not advance the round. Applying the *Go to Start* card to the banker also advances the round.
- Pressed by mistake? Use **“↶ Geçişi Geri Al”** in the top strip or on the finish dialog to undo both the +200 TL and the round advance together.

**Net wealth & settlement**
- Formula: **Net Wealth = Balance + Property Value + House/Konak Value − Unmortgage Cost** (fractions round up to whole TL).
- **Yıldırım:** Properties count at **75%** of price and houses/konaks at **50%** of build cost (standard in-game sale values).
- **Miras:** Properties count at **80%** (selling to Kamu Fonu is also 80%) and each house/konak level counts at **125%** of build cost, rewarding development. Selling houses/konaks mid-game still refunds **50%** in every mode so build-and-sell loops cannot create unlimited money.
- Reaching the target mid-round in Miras does not stop play immediately; the current round finishes first, and anyone who drops below target before round end does not qualify that round.
- **Miras automatic finish:** When the banker closes a round in which the target is met, the app shows **“X kazandı! Hedefe ulaştı”** (X won! Target reached) as its own headline with clear spacing above the separate **En yüksek net servet: N TL** (top net wealth) line—both in the finish dialog and in the setup-screen winner banner—then liquidates assets to net wealth, records the winner in Memories, downloads the memory JSON, and starts the existing confetti + chime celebration with no manual settlement click. An exact tie at the top among qualifiers finishes automatically as shared winners (**“X & Y kazandı! Hedefe ulaştı”**). If the page reloads before saving completes, the pending decision stored in `GameState` resumes automatically.
- **Ties in Yıldırım:** Choose **“1 Tur Daha Devam”** (play one more round; in overtime, a single leader at any round end wins) or **“Beraberlikle Tasfiye Et ve Bitir”** to end in a shared win. A transparent breakdown table is shown at finish and kept in Memories.
- **Manual winner picker:** **Oturumu Bitir** lists each player's **Miras net wealth** (with their balance alongside) and preselects the highest-net-wealth player as the suggested winner (ties broken by balance, then seat order). **Klasik** and **Yıldırım** keep showing **current TL balances** as before; Klasik defaults to no winner. Manual ending does not liquidate assets.

### Monopoly rules (quick reference)

Names and amounts below are the **default template** values; a customized board shows your own values in the Properties and Cards tabs.

- **Setup & Start:** 2–6 players start with **1,500 TL** each. Passing Start pays **+200 TL**.
- **Buying:** Land on an unowned property to buy it at its deed price. If you pass, it stays unowned in Kamu Fonu (Public Fund); **there are no auctions**.
- **Rent:**
  - **Streets:** Unimproved rent, or the deed's house/konak tier. Owning a full color group doubles rent on **unimproved** streets (still doubled on unmortgaged empty lots even if another group member is mortgaged; mortgaged properties collect no rent).
  - **Uğrak Noktası (4 transit stops):** **25 / 50 / 100 / 200 TL** for 1 / 2 / 3 / 4 unmortgaged stops owned.
  - **Kamu Hizmeti (2 utilities):** Dice total **×4** with one utility, **×10** with both.
- **Houses & konak:** You must own the full color group with no mortgages in it. Up to **4 houses + 1 konak** per street. **Even building and even selling** keep the difference within a group to at most 1 level (the app warns and asks for banker confirmation if forced). Selling a building level refunds **50%** of its build cost.
- **Mortgages:** Mortgage a property for **50%** of its price; it collects no rent while mortgaged. Sell all buildings in a color group before mortgaging any property in that group. Lifting a mortgage costs the mortgage amount plus a **10% service fee**.
- **Selling to Kamu Fonu:** An unmortgaged property with no buildings can be sold back for **75%** of its price (**80%** in Miras), becoming unowned again.
- **Kodes:** Landing on *Go to Kodes*, rolling **three doubles in a row**, or drawing a relevant card sends a player to Kodes. To leave: pay **50 TL**, try to roll doubles (pay 50 TL after the third failed attempt), or use a **Kodes exit card**. There are **2 exit cards** in the whole game, usable only while in Kodes.
- **Nasip & Kamu Fonu cards:** The app holds **16 Nasip + 16 Kamu Fonu** cards and reshuffles when a deck runs out. Money, Kodes, and exit-card outcomes are applied by the banker with **Uygula**; movement-only cards are played on the physical board.
  - **Nasip 6–7:** Advance to the nearest Uğrak Noktası; if owned, pay **1.5× rent** (rounded up).
  - **Nasip 8:** Advance to the nearest Kamu Hizmeti; if owned by someone else, roll again and pay **10×** the new dice total.
  - **Nasip 11 & Kamu Fonu 5:** Grant a free Kodes exit card.
- **Taxes & parking:** *Tellidede Mezarlığı* costs **200 TL** and *Lüks Vergisi* costs **100 TL**. **Free Parking neither collects nor pays out money.**
- **Bankruptcy:** A negative balance only triggers a warning in the app. Declaring bankruptcy and handling deeds remain the banker's table decision; nothing is deleted or transferred automatically.

### App features

- **Board editor:** Search, space-type filters, and a “changed only” view; quick inline renaming; live mortgage / lift / Kamu Fonu sale previews; draft JSON export and discard-without-saving.
- **Players tab:** Photo or initial avatars, rename, quick amounts (`+10`…`+500`), custom add/pay with notes, player-to-player transfers, Kodes & exit-card controls, manual bankruptcy flag, and **live net wealth** (with target progress in Miras).
- **Properties tab:** All 40 spaces grouped by color, a **`Sahipli mülk: 0 / 40`** counter totaling owned properties across all players, a detail dialog for ownership (optionally deducting price), building, mortgages, and Kamu Fonu sales, plus a **rent calculator** (normal, Nasip 1.5×, Nasip 10×) with **Calculate → Pay**.
- **Live `Servet Tablosu` (Wealth Table):** Above the tabs on the game screen, sorted descending and updating on every action. In **Miras**, it shows the **exact same net wealth** used by the winner picker and the target check: **Total = balance + properties (80%) + houses/konaks (125%) − mortgage-lift cost**. In **Klasik** and **Yıldırım**, **Total = balance + full title-deed price (`Property.Price`) of owned properties**; the Klasik/Yıldırım balance-based picker and Yıldırım's 75%/50% settlement are unchanged.
- **Cards tab:** Remaining-deck counters, an inline preview panel, and target-player selection. Decks lock while a drawn card is unapplied; undoing a card application brings that card back to the panel.
- **Log & undo:** Every action is timestamped and categorized. The **last 2 actions** can be undone (LIFO) without erasing history—an undo entry is appended instead.
- **Memories:** Finished sessions keep winners (including shared wins), that day's embedded player photos, final balances, settlement breakdowns and pre-settlement property lists (when applicable), and the full log. Export or import single memories or the whole archive as JSON.
- **Photos:** Selected images up to 10 MB are resized in the browser to avatar size (max 512 px JPEG). Carry previous photos into a new session, refresh them individually, or clear them; copies embedded in past memories never change.
- **Auto-save & backup reminder:** State, photos, and memories save automatically to IndexedDB and survive page reloads. **Kalıcı Yap** (Make Persistent) requests browser persistent storage to help prevent automatic eviction; exporting JSON backups is still recommended before switching devices or clearing site data. There is no automatic cross-device sync.
- **Light/dark theme & `tr-TR` numbers:** Mobile-first and comfortable on tablets and desktops. Follows the system `prefers-color-scheme` until you use the small **Açık / Koyu** toggle at the top of the game screen, which remembers your choice in the browser. All in-app amounts and decimals use `tr-TR` formatting (`1.500 TL`, `1,5 kat`).
- **Installable offline PWA:** `manifest.json` (192 & 512 px icons, `#0f766e` theme color, `standalone`) plus a service worker (`sw.js`) that precaches every published file, so the app opens offline after the first online load and runs full-screen like an app when added to a mobile home screen.

### Tech notes

- **Stack:** .NET 10 + Blazor WebAssembly (no external UI component library).
- **Layout:** `src/TontikMonopoly.Core` holds the pure C# rules engine and single-source game data (`Data/GameData.cs`); `src/TontikMonopoly.Web` handles presentation and browser storage.
- **Run locally:**
  ```bash
  dotnet build TontikMonopoly.sln
  dotnet run --project src/TontikMonopoly.Web
  ```
- **Deployment:** Pushes to `main` build and publish to GitHub Pages via GitHub Actions, with content-hashed CSS cache busting and a content-fingerprinted full-file service-worker precache manifest on every release.
