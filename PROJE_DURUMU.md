# Tontikopoly — Proje Durumu

> Bu dosya oturumlar arası devamlılık içindir. Her yeni oturumun **ilk işi** bu dosyayı okumaktır. Her önemli işlemden sonra güncellenir.

**Son güncelleme:** 2026-12-08
**Aşama:** **Üç düzeltme (mod-uyumlu Servet Tablosu, Miras otomatik kazanma duyurusu boşluğu, üst çubukta tek `Oturumu Bitir`) CANLI — PR #8 → `main` `a6ffe06`, Pages `48175642473` build + deploy success.** Tam yeşil geçici koşu **`48174935490`** (`2c256aa`; ürün kodu `af9db69` ile aynı): statik koruma **152/152**, Release `-warnaserror` **0 uyarı/0 hata**, motor **293/293**, `/tontikopoly/` + `en-US` headless Chrome E2E **138/138** (7/7 paket; konsol/sayfa/HTTP hatası **0**, statik sunucu 4xx/5xx **0**). Önceki canlı teslimler: PR #7 (`a657ceb`, Pages `48075404968`; motor 126/126, E2E 81/81), PR #6 (`b60c61b`, Pages `48053732626`), PR #5 (`64ce802`, Pages `48040225460`). En üstteki **“Üç düzeltme: mod-uyumlu Servet Tablosu, duyuru boşluğu, tek Oturumu Bitir (2026-12-08)”** bölümü güncel teslimi özetler.

### Üç düzeltme: mod-uyumlu Servet Tablosu, duyuru boşluğu, tek Oturumu Bitir (2026-12-08)

Kullanıcı kapsamı (*“şu üç düzeltmeyi yap, başka hiçbir şey ekleme”*): **1)** Servet Tablosu, kazanan seçme ekranı ve otomatik kazanma kontrolü mod içinde tutarlı olsun: Miras’ta hepsi `%80` üzerinden, Klasik ve Yıldırım’da tam fiyat üzerinden; Miras’ta tablodaki rakam hedef kontrolündeki rakamla birebir aynı olsun. **2)** Miras otomatik kazanma duyurusunda başlık ile tutar arasındaki eksik boşluk/margin düzeltilecek. **3)** Üst çubuktan `Yeni Oturum` kaldırılacak, yalnızca `Oturumu Bitir` kalacak; akış kazanan seç → kaydet ve bitir → kurulum ekranı olarak sürecek.

**Teslim:** **PR #8** (`https://github.com/omermy09/tontikopoly/pull/8`) `OPEN / MERGEABLE / CLEAN` (+152/−58, 10 dosya) doğrulanıp **2026-12-08T22:22:20Z** squash ile `main`'e alındı: **`a6ffe06612387bc8c03e3b1f6cd48e52496e589c`** (`a6ffe06`). GitHub Pages Actions koşusu **`48175642473`** (**build 1 dk 5 sn + deploy 10 sn success**; job `147864808104` / `147865526538`; canlı: `https://omermy09.github.io/tontikopoly/`). PR öncesi `tmp-verify.yml` kaldırıldı (`58387e7`) ve tüm geçici koşular (`48170418270`, `48170630631`, `48170891212`, `48171337428`, `48171815361`, `48172273769`, `48172660920`, `48173064440`, `48174003026`, `48174473146`, `48174935490`) silindi; `main` iş akışlarında yalnızca `deploy.yml` vardır. Üç madde de kullanıcıya test kanıtlarıyla raporlandı.

- **Zorunlu okuma ve taban:** Önce `PROJE_DURUMU.md` (532 satır) → sonra `CLAUDE.md` (103 satır) komut çalıştırmadan okundu. Arena dizini yine sığ `00e480d` tabanındaydı; tüm değişmiş/izlenmemiş dosyaların blob özetleri `origin/main` (`a657ceb`) ile birebir doğrulandıktan sonra mevcut dal `arena/bafa5268-tontikopoly` çalışma ağacı korunarak `a657ceb`’e hizalandı (tek fark `96eff19` durum notuydu).
- **Kullanıcı netleştirmeleri (`ask_user`):**
  - `miras_formula = miras_full_net`: Miras ortak hesabı mevcut tam net servettir: `Nakit + Mülk (%80) + Ev/Konak (%125) − İpotek kaldırma` (küsurat yukarı). Ev/konak ve ipotek varken de tablo = kazanan ekranı = hedef kontrolü = oyuncu şeridi.
  - `classic_yildirim_formula = table_only`: Yalnızca canlı Servet Tablosu moda uyarlanır; Klasik/Yıldırım tablosu tam tapu fiyatını (`Nakit + Σ Price`) gösterir, Klasik/Yıldırım kazanan ekranı nakit göstermeye ve Yıldırım bitişi `%75/%50` tasfiyeye devam eder.
- **Uygulama (yalnızca 3 madde + ilgili belge satırları):**
  - **Madde 1:** `WealthCalculator.CalculateBoardStanding(players, properties, rules)`: `rules.HasWealthTarget` (Miras) olduğunda her satır doğrudan `Calculate(player, properties, rules)` (`WealthBreakdown`) sonucundan `FromNetWealth` ile kurulur; `BoardWealthEntry.Total = Balance + PropertyValue + StructureValue - MortgageCost` olduğundan `WealthBreakdown.NetWealth` ile birebir aynıdır, sıralama da `GetStandings` ile aynıdır (`Total` ↓ → `Balance` ↓ → `PlayerId`). Klasik/Yıldırım `FromDeedPrice` ile tam `Price` toplamını korur. `BoardWealthEntry` `StructureValue`, `MortgageCost`, `UsesNetWealth`, `PropertyValuePercent`, `StructureValuePercent` alanlarıyla genişletildi (varsayılanlar geriye dönük 5 argümanlı kurulumu bozmaz). `WealthTable.razor`: Miras’ta `data-wealth-kind="net-servet"` ile 6 sütun (`Oyuncu · Nakit · Mülk (%80) · Ev/Konak (%125) · İpotek − · Toplam`), tepedeki tam eşitler birlikte `leader`; Klasik/Yıldırım’da `data-wealth-kind="tam-fiyat"` ile mevcut 4 sütun. `GameScreen` panel alt başlığı moda göre formülü yazar; `RefreshWealth` `Engine.Rules` geçirir.
  - **Madde 2:** Otomatik bitiş penceresinde (`.auto-finish-modal`) başlık `#auto-finish-title.winner-headline` alt boşluğu **12 px**; tutar ayrı `[data-auto-finish-amount]` satırı (`En yüksek net servet: N TL`, alt boşluk 10 px), açıklama `.auto-finish-note` olarak ayrıldı. Kurulum ekranı `.winner-announcement` `gap: 4px → 8px`; başlık `.winner-announcement-title` ve tutar/özet `.winner-announcement-detail` blok öğelerdir. `GameEngine.LiquidateAndEndSession` günlüğündeki bitişik `\"…Hedefe ulaştı Net servet: …\"` metni `\"…Hedefe ulaştı. Net servet: …\"` olarak noktayla ayrıldı.
  - **Madde 3:** `GameScreen` üst çubuğundan `Yeni Oturum` düğmesi ve yalnızca onun çağırdığı `RequestNewSessionAsync` kaldırıldı; tek kapatma düğmesi `Oturumu Bitir` → `OpenEndDialog` → `EndSessionAsync` → `SaveMemoryAndResetAsync` → `PrepareNewSession` akışı korunur (`ConfirmAsync` içe aktarma ve diğer ekranlarda kullanıldığı için `GameSession`’da kalır).
  - **Belgeler:** `CLAUDE.md` §5 ve `README.md` TR/EN tablo formülü, duyuru ayrımı ve tek `Oturumu Bitir` düğmesiyle güncellendi. Yeni proje/klasör/paket yok; `GameState`/anı şeması değişmedi.
- **Tam yeşil doğrulama — geçici koşu `48174935490` (`2c256aa`, 1 dk 42 sn; ürün kodu `af9db69` ile birebir aynı):**
  - **Statik koruma:** **152/152** — yeni yasak terim **0** (yalnızca tabandan bilinen mevcut istisnalar), YAML 1.2 ayrıştırma geçti, `Core` katman saflığı temiz, `src/` içinde `Yeni Oturum` / `RequestNewSessionAsync` **0**, `OpenEndDialog` üst çubukta tek, `sw.js` ve `index.html` satır içi betikleri `node --check` temiz.
  - **Derleme:** `dotnet build TontikMonopoly.sln -c Release -warnaserror` → **0 uyarı / 0 hata**; `dotnet publish … -warnaserror` da geçti.
  - **Motor (`/tmp/motor` konsolu, `TreatWarningsAsErrors`): 293/293.** Klasik ve Yıldırım canlı tablosunda tam tapu fiyatı (`Mehmet 1.550 + 920 = 2.470`, ipotekli tapu da tam `Price`; Yıldırım bitiş neti `%75/%50` = `2.155` ayrı); Miras’ta her adımda `CalculateBoardStanding.Total == GetWealth.NetWealth == GetStandings` (`Ayşe 2.400`, `Mehmet 1.550 + 736 (%80) + 63 (%125 yukarı) − 110 = 2.239`, lider tam fiyatın aksine Ayşe); bankacı dışı geçiş turu kapatmaz (`Mehmet 2.439`); bankacı geçişinde tablo = hedef kontrolü = `TopWealth` (`2.600`); tam eşik (`2.500`), tur sonuna kadar hedef altına düşenin elenmesi, hedefte kimse yoksa 2. tur, tepede tam eşitlikte ortak kazanan (`WinnerId=null`, geride kalan hedef-geçen katılmaz), tam bölünmeyen fiyatlarda yukarı yuvarlama paritesi (`61→49`, `65→52`, `45→57`, kaldırma `36`, net `1.122`), bankacı `GoToStart` kartıyla otomatik bitiş, tasfiye öncesi `UndoLast`, `GameState` JSON turu + eski `autoFinish:false` Miras kaydının `LoadState` yükseltmesi, tasfiye sonrası bakiye=net ve varlık sıfırlama + tasfiye öncesi etiketlerin korunması; **Madde 2** için `ModeFinished` günlüğünde `\"…Hedefe ulaştı. Net servet: …\"` noktalı ayrım ve bitişik `\"Hedefe ulaştı Net servet\"` kalmaması; Klasik manuel bitişin tasfiyesiz / nakit günlüklü kalması (`39. tapu Ayşe'de`), Miras manuel bitişin `net + nakit` yazıp tasfiye etmemesi, `PrepareNewSession` ile kurulum durumu + oyuncuların korunması; Yıldırım son tur / eşitlik / `1 Tur Daha Devam` / uzatmada tek lider / `%75/%50` tasfiye (`WinnerAnnouncement=null`); `en-US` kültürü altında `GameData.Tl` `tr-TR` ve Miras tablo/net paritesi.
  - **Publish + `/tontikopoly/` `en-US` headless Chrome E2E: 138/138 kontrol, 7/7 paket, konsol / sayfa / HTTP hatası 0, statik sunucu 4xx/5xx kaydı 0:**
    1. **S1 Klasik + tek düğme (23):** üst çubukta tam **1** `Oturumu Bitir`, **`Yeni Oturum` 0**; tıklayınca `confirm` yok, `data-amount-kind="nakit"` kazanan ekranı (`Kazanan yok / Ayşe (1.500 TL) / Mehmet (1.500 TL)`); tablo `tam-fiyat` 4 sütun, `Nuru Bedii` ile `1.900 TL`; `Vazgeç` anı yazmaz; kazanan seç → **Bitir ve Kaydet** → anı JSON indirilir, `history-v1` 1 kayıt (tasfiyesiz, 39. tapu Ayşe’de), kurulum ekranına dönülür, 2 oyuncu korunur, 1 `tontik.celebrate("Ayşe")`.
    2. **S2 Yıldırım (14):** tek `Oturumu Bitir`; canlı tablo tam tapu `1.900 TL`, oyuncu kartı `%75` neti `1.800 TL`; kazanan ekranı nakit; 2. tur `Son tur!` → onaylı bitiş penceresi `Mülk (%75) / Ev/Konak (%50)` → tasfiye anısında Mehmet `1.800`, `winnerAnnouncement=null`.
    3. **S3 Miras parite (20):** tablo `net-servet` 6 sütun (`Mülk (%80) · Ev/Konak (%125) · İpotek −`); yalnız `Nuru Bedii` ile eski hatalı `1.900` yerine **`1.820 TL`**; kahverengi set + 1 ev + ipotekli `Cep İstasyonu` ile tablo `1.550 | 576 | 63 | −110 | `**`2.079 TL`** = oyuncu şeridi `Net Servet: 2.079 TL` = kazanan ekranı `Mehmet — Servet: 2.079 TL (nakit 1.550 TL) · Önerilen` ve öneri ipucu `2.079 TL`.
    4. **S4 Miras tek kazanan otomatik bitiş + boşluk (29):** `2.520 TL` hedefte; tur ortasında `Hedef aşıldı — tur sonu bekleniyor`; bankacı geçişinde tıklamasız bitiş: pencerede `#auto-finish-title` (`Mehmet kazandı! Hedefe ulaştı`) `margin-bottom: 12px` ve ayrı `[data-auto-finish-amount]` (`En yüksek net servet: 2.520 TL`, gerçek kutu boşluğu **≥10 px**); kurulum bandında başlık ile `2.520 TL net servet · Hedef 2.500 TL · 1. tur sonu…` ayrı bloklar, `row-gap: 8px`, gerçek boşluk **≥8 px**, `scrollY=0`; tek `history-v1` yazımı, anı neti `2.520` = tablo = hedef kontrolü, günlükte `Hedefe ulaştı. Net servet: Mehmet (2.520 TL).`, bitişik metin yok, 1 indirme, 1 kutlama.
    5. **S5 Miras ortak kazanan + özel hedef (14):** özel hedef `2.200`; geçiş sonrası iki lider `2.400` → pencere ve bant `Ayşe & Mehmet kazandı! Hedefe ulaştı` + `En yüksek net servet: 2.400 TL` / `2.400 TL net servet · Hedef 2.200 TL`, her iki yüzeyde boşluk eşiği geçti; `winnerId=null`, `winnerIds=[1,2]`, tek kayıt, ortak kutlama etiketi.
    6. **S6 Uzun ad + reload + 375/320 px (26):** 24 karakterlik iki adla reload sonrası `net-servet` tablo ve `2.600 TL` korunur; pencere boşluğu ≥10 px; **375 ve 320 px**’de kazanan bandı + başlık + tutar satırı görünüm alanına sığar (`bannerFits=true`, boşluk ≥8 px) ve bant sayfa taşmasına yol açmaz; 320 px’de yeni oturumda `Oturumu Bitir` tek ve görünür alanda çalışır, `Vazgeç` önceki anıyı korur. *Kapsam notu:* 320 px kurulum ekranındaki +45 px sayfa taşması tanıda dokunulmayan `.setup-player` satırındaki 24 karakterlik `<strong>` ad + `span.muted.small` bakiyeden (`right=340/365`) kaynaklanır; `winner-announcement` taşan öğeler arasında değildir. “Başka hiçbir şey ekleme/değiştirme” sınırı gereği `.setup-player` CSS’ine dokunulmadı.
    7. **S7 PWA + tema (12):** `manifest.json` / `sw.js` yer tutucuları dolu, SW kontrolü aktif, tema `aria-pressed=false→true` ve `localStorage` kalıcı, `setOffline(true)` altında `/tontikopoly/` reload ile Miras tablosu ve tek `Oturumu Bitir` çalışır.
  - **Ara koşu notu (`src/` hatası yok):** `48170418270`–`48174473146` kırmızıları yalnızca geçici betik/altyapı düzeltmeleriydi (`static` yerel parite yardımcısı; motoru `en-US` yerine uygulamayla aynı `tr-TR` kültüründe koşturma + `OwnerId=1` beklentisi; `parts` listesinde E2E bloğunun `serve.py` heredoc’undan önce yinelenmesi; `cleanup` içinde `pipefail`/SIGPIPE; `addInitScript` gözlemcisini `document.documentElement` yerine `document`’a bağlama; JS dizi derin eşitliği ve `<th>` büyük harf normalizasyonu). Ürün kodu ilk commit `af9db69`’den beri değişmedi; tüm geçici koşular ve `tmp-verify.yml` PR öncesi kaldırılır.
- **Temizlik ve yayın:** `58387e7` ile `tmp-verify.yml` kaldırıldı ve `af9db69..58387e7` arasında `src/`, `CLAUDE.md`, `README.md` farkının boş olduğu doğrulandı; 11 geçici koşu `DELETE /actions/runs/{id}` ile silindi. PR #8 `MERGEABLE / CLEAN` iken `gh pr merge 8 --squash` → **`a6ffe06`**; `gh run watch 48175642473 --exit-status` → **0** (`build` + `deploy` success, `2026-12-08T22:23:45Z`).

### Miras kazanan ekranı ve otomatik hedef bitişi (2026-12-08)

Kullanıcı kapsamı (2 madde): **1)** Elle **Oturumu Bitir** kazanan seçiminde tutarlar moda göre olsun: Miras’ta her oyuncunun servet toplamı gösterilsin ve en yüksek servetli oyuncu önerilsin; Klasik ve Yıldırım’da mevcut hâliyle **nakit** gösterilmeye devam etsin. **2)** Miras’ta servet hedefe (`2.500 / 3.000 / 4.000 TL` veya özel hedef) ulaştığında oyun tur sonunda bunu otomatik algılasın: ekranda **`X kazandı! Hedefe ulaştı`** net duyurusu çıksın, oturum kazanan kaydedilerek bitirilsin, mevcut konfeti + ses kutlaması tetiklensin; kullanıcının elle bitirmesine gerek kalmasın. Teslimde hem Miras hedefli oturumda otomatik kazanma hem Klasik kazanan ekranının nakit göstermesi test edilip raporlanacak.

**Teslim:** **PR #7** (`https://github.com/omermy09/tontikopoly/pull/7`) `OPEN / MERGEABLE / CLEAN` (+400/−29, 14 dosya) doğrulanıp **2026-12-08T13:55:09Z** squash ile `main`'e alındı: **`a657cebc6c6038e15fc40fe20326805614ca6e69`** (`a657ceb`). GitHub Pages Actions koşusu **`48075404968`** (**build 44 sn + deploy 10 sn success**; canlı: `https://omermy09.github.io/tontikopoly/`). `main` ağacında yalnızca `deploy.yml` vardır; geçici doğrulama iş akışı ve tüm geçici koşular (`48072742935`, `48072988663`, `48073154940`, `48073920826`, `48074618156`) kaldırılmıştır. Her iki madde de kullanıcıya test kanıtlarıyla raporlandı.

- **Zorunlu okuma ve taban:** Önce `PROJE_DURUMU.md` (501 satır) → sonra `CLAUDE.md` (101 satır) okundu. Arena yeni oturumda yerel kopyayı sığ `00e480d` tabanına açmıştı; çalışma ağacındaki tüm izlenmemiş dosyaların blob özetleri `origin/main` (`b60c61b`) ile birebir doğrulandıktan sonra mevcut dal (`arena/bafa5268-tontikopoly`) çalışma ağacı korunarak `b60c61b`’e hizalandı (tek fark PR #6 yayın notuydu). Uzak dal ucu önceki squash öncesi `cc9d2cf` olduğundan itme `--force-with-lease` ile yalnızca bu dala yapılacak.
- **Kullanıcı netleştirmeleri (`ask_user`):**
  - `miras_total = net_wealth`: Mevcut Miras net serveti korunur (`WealthCalculator.Calculate`: nakit + mülk `%80` + ev/konak `%125` − ipotek kaldırma, küsurat yukarı). Kazanan ekranı, hedef kontrolü, ilerleme çubuğu ve tasfiye aynı net serveti kullanır; canlı **Servet Tablosu** tam tapu `Price` toplamı olarak ayrı kalır.
  - `miras_tie = auto_shared`: Tur sonunda hedefi geçenlerin en yüksek net serveti tam eşitse de elle işlem istenmez; **`X & Y kazandı! Hedefe ulaştı`** ile ortak kazananlar (`WinnerId = null`, `WinnerIds` dolu) kaydedilip oturum otomatik biter. **Yıldırım** (`AutoFinish = false`) son tur / eşitlik / `1 Tur Daha Devam` / tasfiye onayı akışını korur.
- **Uygulama:**
  - **Madde 1 (`GameScreen.OpenEndDialog` + `_showEnd` modalı):** `OpenEndDialog` önce `RefreshWealth()` çağırır. Miras’ta (`Rules.HasWealthTarget`) seçenekler `Ad — Servet: N TL (nakit M TL)` biçimindedir; en yüksek net servetli satır `· Önerilen` işaretiyle seçili gelir (`SuggestedStanding`: `NetWealth` azalan → `Balance` azalan → `PlayerId`; `GetStandings` ile aynı sıra). Eşitlik notu ve `%80 / %125` oranları `Engine.Rules` üzerinden yazılır. Klasik ve Yıldırım `<option>` metni birebir `Ad (N TL)` (nakit) kalır; Klasik varsayılanı `Kazanan yok`, Yıldırım önseçimi mevcut davranışıyla korunur. Manuel Miras bitiş günlüğü (`ManualEndAmount`) net servet + nakit yazar; manuel bitiş yine tasfiye yapmaz.
  - **Madde 2 (`Core`):** `ModeFinishSummary.AutoFinish`, `[JsonIgnore] WinnerLabel / TargetWinAnnouncement / TopWealth` eklendi; `OpenFinish` Miras’ta `AutoFinish = Rules.HasWealthTarget` üretir ve `AdvanceRound` sonucu/günlüğü `"{tur}. tur bitti. X kazandı! Hedefe ulaştı (N TL net servet)."` içerir (hem `PassStart` hem bankacı `GoToStart` kartı aynı yoldan geçer). `LiquidateAndEndSession` duyuruyu `SessionMemory.WinnerAnnouncement` alanına ve `ModeFinished`/`SessionEnd` günlüğüne işler. `ContinueAfterTie` yalnızca `AutoFinish: false` eşitliklerde çalışır. `LoadState`, eski sürümden kalan Miras `PendingFinish` kaydını otomatik bitişe yükseltir.
  - **Madde 2 (`Web`):** `GameScreen.TryStartAutoFinish` (`OnInitialized` + `OnSessionChanged`, oturum/tur/kazanan anahtarıyla tek sefer, geri alma/Dispose korumalı) Miras bitişinde önce **`X kazandı! Hedefe ulaştı`** + `WealthTable` dökümünü gösteren `data-auto-finish="true"` pencereyi basar; kullanıcı tıklaması olmadan `AutoFinishModeSessionAsync` → mevcut `LiquidateAndEndSession` → `SaveMemoryAndResetAsync` (`tontik.celebrate` yalnızca `EffectiveWinnerIds.Count > 0` ise, `History.AddAsync`, anı JSON indirme, `Photos.MarkCarriedOverAsync`) yürütür. `Session.WinnerAnnouncement` + `Session.Announcement` **`PrepareNewSession()`’dan ÖNCE** yazılır; `SetupScreen` üstte büyük `.winner-announcement` başlığı + net servet/hedef/tur/kayıt özeti gösterir; bant DOM’a basıldıktan sonra `SetupScreen.OnAfterRenderAsync` duyuru başına bir kez `tontik.revealTop` çağırır (önce gerçek başa `scrollTo(0,0)`, yalnızca kısa ekranda bant sığmıyorsa `scrollIntoView`). Sayfa karar ile kayıt arasında yenilenirse `state-v3` içindeki `PendingFinish` ile otomatik tamamlanır. `GecmisTab` anı detayında hedef duyurusu görünür; `GameModeLabels` açıklaması güncellendi. **`RequestNewSessionAsync`’e dokunulmadı.**
- **Ara doğrulama notları (`src/` hatası değil / E2E bulgusu):** `48072742935` (derleme 0/0 + statik koruma yeşil, motor 118/126) ve `48072988663` (125/126) kırmızıları `/tmp` motor senaryosundaki bakiye kurulumu unutumlarıydı (Mehmet’e +200 eklenmemesi; Yıldırım eşitliği için bankacının iki +200 geçişinin eşitlenmemesi ve Ayşe’nin iki geçiş sonrası 2.400 TL olması). `48073154940`: derleme 0/0, motor **126/126**, E2E 64/66 (paket 1/2/3/5/7 yeşil; paket 6 yardımcısı önceki 2 oyuncuyu hesaba katmadı, paket 4 tanısı eksikti). `48073920826`: derleme 0/0, motor **126/126**, E2E 68/69 — **gerçek küçük UI bulgusu yakaladı:** otomatik bitiş, oyun içi duyuru, tek anı, indirme ve `tontik.celebrate("Mehmet")` doğruydu; ancak `revealTop` içindeki `scrollTo(0,0)` hemen ardından gelen koşulsuz `scrollIntoView({block:"start"})` sayfayı `366 px`’e bırakıyordu. `revealTop` koşullu hâle getirildi ve çağrı `SetupScreen.OnAfterRenderAsync`’e taşındı.
- **Tam yeşil doğrulama — geçici koşu `48074618156` (`a6f405b`, 1 dk 43 sn):**
  - **Statik koruma:** `src/` + `README.md` + `CLAUDE.md` yasak terim taraması **0** (`sw.js` içindeki “önbelleğe dolar” fiili hariç), `Core.csproj` paket/Razor/JSInterop bağımlılığı yok, `RequestNewSessionAsync` gövdesi tabanla birebir, satır içi JS + `sw.js` `node --check` temiz.
  - **Derleme:** `dotnet build TontikMonopoly.sln -c Release -warnaserror` → **0 uyarı / 0 hata**.
  - **Motor (`/tmp` konsolu, `TreatWarningsAsErrors`): 126/126.** Miras’ta tur ortasında bitmeme; bankacı dışı geçişin turu kapatmaması; tam hedef (`2.500`) ve geçiş bonusuyla eşiğe ulaşma; tur sonundan önce hedef altına düşünce 2. tura devam; `%80 mülk + %125 ev (50→63) − ipotek kaldırma (110)` net servetinin hem nakitten (`Ayşe 2.400 nakit` vs `Mehmet 1.900 nakit`) hem tam tapu Servet Tablosu’ndan (`2.470 ≥ 2.400` iken net `2.279 < 2.400` bitirmez; net `2.429` olunca **Mehmet** kazanır) ayrışması; tasfiyede bakiyelerin net servete eşitlenmesi, tapu/ev/ipotek sıfırlanması ve tasfiye öncesi mülk etiketlerinin korunması; `AutoFinish` kilitleri; `X kazandı! Hedefe ulaştı` duyurusunun geçiş/`ModeFinished`/`SessionEnd` günlüğüne ve `SessionMemory.WinnerAnnouncement` + JSON turuna yazılması; tepede tam eşitlikte **ortak kazanan** (geride kalan hedef-geçen katılmaz; `ContinueAfterTie` reddedilir); bankacı **Nasip / Kamu Fonu `GoToStart`** kartıyla otomatik bitiş (özel +250 geçiş eşitlemesi dahil); `GameState` JSON’da `autoFinish` kalıcılığı, `[JsonIgnore]` duyuru yeniden hesabı, eski `autoFinish:false` Miras kaydının `LoadState` yükseltmesi, tasfiye öncesi **geri alma**; özel başlangıç `2.000` → alt sınır `2.100` ve özel hedef `2.750`; **Yıldırım** son tur / eşitlik / `1 Tur Daha Devam` / manuel tasfiye (`WinnerAnnouncement=null`); **Klasik** nakit günlüğü ve tasfiyesiz anı; Miras manuel bitişte `net servet + nakit` günlüğü; kira/tam set/eşit inşa/%50 ev iadesi/%80–%75 Kamu Fonu satışı/ipotek/Uğrak 1,5 kat/hizmet ×4–×10/Kodes 2 çıkış kartı/deste yenileme/şablon kilidi/`PrepareNewSession`/`en-US` altında `GameData` `tr-TR` biçimi.
  - **Publish + E2E:** `deploy.yml` ile aynı `<base href="/tontikopoly/">`, `app.css?v=<sha12>` ve SW içerik parmak izi + tam önbellek gömme + `404.html` dönüşümü; `/tontikopoly/` alt yolunda `en-US` headless Chrome → **81/81 kontrol, 7/7 paket, konsol / sayfa / HTTP hatası 0**, statik sunucu 4xx/5xx kaydı 0:
    1. **Klasik:** kazanan listesi `data-amount-kind="nakit"`, varsayılan `Kazanan yok`, seçenekler birebir `Kazanan yok / Ayşe (1.500 TL) / Mehmet (2.000 TL)` (mülk eklenmez); manuel bitiş tasfiyesiz anı + kutlama; `Yeni Oturum` reddi/kabulü ve anı korunumu; `Sahipli mülk: 1 / 40`; canlı Servet Tablosu `1.900 TL`; `en-US` tarayıcıda `tr-TR` sayılar.
    2. **Yıldırım:** seçenekler `Ayşe (2.000 TL) / Mehmet (1.500 TL)` nakit; `Vazgeç` kayıt üretmez; 2. turda `Son tur!`; tur sonunda `[data-auto-finish]` **açılmaz**, kullanıcı kararı olmadan Geçmiş boş kalır, `Tasfiye Et ve Oturumu Bitir` ile `%75/%50` net servet (`2.400 TL`) kaydedilir.
    3. **Miras manuel pencere:** Ayşe `2.000 nakit / 2.000 net`, Mehmet `1.700 nakit + Nuru Bedii %80 (320) = 2.020 net` (canlı Servet Tablosu `2.100` tam tapu); `data-amount-kind="net-servet"`, seçenekler `Ayşe — Servet: 2.000 TL (nakit 2.000 TL)` ve `Mehmet — Servet: 2.020 TL (nakit 1.700 TL) · Önerilen`, önseçim **Mehmet**; `%80 / %125` açıklaması; 320 px taşma yok; `Vazgeç` oturumu kapatmaz; onaylanırsa günlük `2.020 TL net servet, 1.700 TL nakit`.
    4. **Miras otomatik kazanma (2.500 TL hedef):** tur ortasında `Hedef aşıldı — tur sonu bekleniyor` uyarısı ve bitmeme; bankacı dışı geçiş `+200`; sayfa en alttayken bankacı `Turu Bitir` → oyun içinde `[data-auto-finish="true"]` **`Mehmet kazandı! Hedefe ulaştı`** (elle tasfiye düğmesi yok) → hiç tıklamadan anı JSON indirme (`tontikopoly-ani-YYYYMMDD-HHmm.json`: `winnerId=Mehmet`, `2.700 TL net servet`, Ayşe `1.700`, tüm tapular sahipsiz, günlükte duyuru), kurulum ekranında `scrollY=0` ve tamamı görünür `.winner-announcement` (`2.700 TL net servet · Hedef 2.500 TL · 1. tur sonu · 1 anı`), IndexedDB `history-v1` tam **1** kayıt, `state-v3` sıfırlanmış; `tontik.celebrate` tam **1 kez** `"Mehmet"` ile `2.000–6.000 ms` gecikmede çağrıldı ve gecikme sonunda `canvas.tontik-confetti` + ≥4 osilatörlü `≤0,085` kazançlı ezgi kurulum ekranında çalıştı; 1280 / 320×760 / 320×420 px taşma ve görünürlük geçti.
    5. **Miras özel hedef (2.200 TL):** son hamlede hedef altına düşünce 2. tura devam; 2. tur sonunda `2.200 = 2.200` eşitliğinde tıklamasız **`Ayşe & Mehmet kazandı! Hedefe ulaştı`**, `winnerId=null` + 2 `winnerIds`, `"Ayşe & Mehmet (Beraberlik)"`, tek anı ve `"Ayşe & Mehmet"` kutlaması.
    6. **Yenileme + uzun isim:** `autoFinish` alanı olmayan eski v3.2 `pendingFinish` IndexedDB’den yenilemede tıklamasız yükseltilip tek anı + duyuru + 1 kutlamayla tamamlandı; 24 karakterli iki yeni oyuncuda (önceki 2 oyuncu korunurken) en yüksek net servet önseçimi ve 320 / 375 px yatay taşma yok.
    7. **PWA / çevrimdışı / tema:** yayın `index.html` (`base`, `app.css?v`, `revealTop`), `manifest.json` (`standalone`, 192/512), `sw.js` yer tutucuları gömülü ve `index.html`/`icon-512.png` önbellekte; tema `aria-pressed` geçişi; SW kontrolü sonrası **çevrimdışı yenilemede** oturum IndexedDB’den açıldı.
- **Temizlik ve yayın:** Geçici koşular `48072742935`, `48072988663`, `48073154940`, `48073920826`, `48074618156` silindi; `.github/workflows/tmp-verify.yml` PR öncesi kaldırıldı (`main` ağacında yalnızca `deploy.yml`). PR #7 → squash **`a657ceb`**, Pages **`48075404968`** build + deploy **success** ile canlıdadır.

### 7 maddelik kullanıcı listesi (2026-12-08)

Kullanıcı kapsamı (yeni fikir yok, yalnızca yazılanlar): **1)** önce `Yeni Oturum` kontrolü (çalışıyorsa dokunma, “çalışıyor” de); **2)** her yerde `tr-TR` sayı (`1.500 TL`, `1,5 kat`); **3)** Emlak başlığı `Sahipli mülk: 0 / 40` (tüm oyuncuların sahipli mülk toplamı); **4)** PWA (`manifest.json`, tema rengi, 192/512 px ikonlar, tüm dosyaları önbelleğe alan SW, `index.html` bağlantı + kayıt, mobilde Ana ekrana ekle tam ekran uygulama gibi + çevrimdışı açılış); **5)** tahtada canlı, azalan **`Servet Tablosu`** = nakit + mülklerin şablondaki `Property.Price` değeri; **6)** tahta üstünde küçük açık/koyu düğmesi, tarayıcıda kalıcı, seçim yoksa sistem teması; **7)** oturum bitip kazanan seçilince **2–6 sn rastgele gecikmeyle** konfeti + kısa ve çok yüksek olmayan kutlama sesi. Her madde tek tek test edilip #1 bulgusuyla raporlanacak.

**Teslim:** **PR #6** (`https://github.com/omermy09/tontikopoly/pull/6`) `OPEN / MERGEABLE / CLEAN` (+1057/−112, 23 dosya) doğrulanıp **2026-12-08T11:50:58Z** squash ile `main`'e alındı: **`b60c61b10f5696a627d5fe6bda39122731b7f33b`** (`b60c61b`). GitHub Pages Actions koşusu **`48053732626`** (`Pages taban yolu + CSS/PWA önbellek kırıcı` adımı dahil **build + deploy success**; canlı: `https://omermy09.github.io/tontikopoly/`). `main` ağacında yalnızca `deploy.yml` vardır; geçici doğrulama iş akışı ve tüm geçici koşular kaldırılmıştır.

Zorunlu okuma sırası uygulandı: `PROJE_DURUMU.md` (451 satır) → `CLAUDE.md` (97 satır). Dal `origin/main` (`64ce802`) ile birleştirildi (`e79e420`; `main` ile tek fark bu durum dosyasındaki PR #5 teslim satırıydı).

- **1) `Yeni Oturum` — BULGU: ÇALIŞIYOR, koda dokunulmadı.**
  - Değişiklik öncesi mevcut kaynak yayımlanıp headless Chrome’da `/tontikopoly/` altında ayrı koşuyla sınandı: **`48045859440` = success** (kayıt sonrası silindi).
  - Doğrulananlar: aktif oturum yeniden yüklemede korunuyor; onay **iptal** edilince oyun ekranı ve bakiye/ilerleme kalıyor; onay **kabul** edilince oyun ekranı kapanıp başlangıç/oyuncu kurulum ekranı (`Oturumu Başlat`, oyuncu ekleme, korunan oyuncu listesi) açılıyor; IndexedDB `state-v3` içinde `isSessionStarted=false`, bakiyeler `1500`, sahiplikler sıfır ve eski işlem günlüğü taşınmıyor; tekrar yeniden yüklemede kapanan oturum dirilmiyor; konsol/sayfa/HTTP hatası 0. `RequestNewSessionAsync` gövdesi değiştirilmedi.
- **2) `tr-TR` sayı biçimi:**
  - `GameData.TrCulture` (`CreateTrCulture`: ondalık `,`, binlik `.` açıkça sabit; dar ICU / sabit kültürde de aynı sonuç), `GameData.Tl`, `GameData.SignedTl` (`+1.500 TL` / `-1.500 TL` / `0 TL`), `GameData.RatioText(150)` → `"1,5"` eklendi.
  - `Program.cs` `DefaultThreadCurrentCulture`, `DefaultThreadCurrentUICulture`, `CurrentCulture`, `CurrentUICulture` değerlerini `GameData.TrCulture` yapar; `Web.csproj`’de `InvariantGlobalization=false` + `BlazorWebAssemblyLoadAllGlobalizationData=true`.
  - `GameEngine` içindeki tüm ham `{...} TL` birleştirmeleri `:N0`’ye, `{amount:+#;-#;0}` özel biçimi `GameData.SignedTl`’ye çevrildi; `EmlakTab`, `PlayersTab`, `GameScreen`, `TemplateCardFields` içindeki ham tutarlar `N0` yapıldı. `GameData` Nasip 6–7 metni `1,5 katını`, `GameEngine` Uğrak açıklaması ve `RentTypeLabels` `GameData.RatioText(UgrakNoktasiCardRentPercent)` ile `1,5 kat` üretir. Satır içi CSS yüzdeleri tam sayıdır; JSON sayısal alanları `System.Text.Json` ile invariant kalır (durum şeması/sürümü değişmedi).
- **3) Emlak sayacı:** `EmlakTab.razor` panel başlığı `Sahipli mülk: @OwnedCount / @State.Properties.Count` (varsayılan `Sahipli mülk: 0 / 40`; `OwnedCount = State.Properties.Count(p => p.HasOwner)` tüm oyuncuların toplamıdır).
- **4) PWA + çevrimdışı + standalone:**
  - `wwwroot/manifest.json`: `name`/`short_name` **`Tontikopoly`**, `lang: "tr"`, `id/start_url/scope: "./"` (kökte `/`, Pages’te `/tontikopoly/` çözülür), **`display: "standalone"`**, `background_color: "#f4f1ea"`, **`theme_color: "#0f766e"`**, 192×192 ve 512×512 PNG (`any` + `maskable`).
  - Blazor şablonunun varsayılan mor `@` ikonu yerine kâğıt/turkuaz tahta çerçeveli opak **T** ikonu üretildi: `icon-192.png` (192×192), `icon-512.png` (512×512), aynı çizimden `favicon.png` (32×32). Ana işaret maskable güvenli çember içindedir.
  - `wwwroot/sw.js`: tüm yollar `registration.scope` altına çözülür; kurulumda 6 eşzamanlı işçiyle kabuk + yayımlanan tüm sıkıştırılmamış dosyalar (`PUBLISHED_PATHS`) önbelleğe alınır, `index.html` hem kapsam kökü hem `index.html` anahtarında tutulur; `app.css?v=…` gibi sorgular normalize edilir. Gezinme ağ öncelikli + çevrimdışında önbellek kabuğu; yayımlanan varlıklar önbellek öncelikli + eksikse ağdan doldurma; geliştirmede (`__TONTIK_BUILD_ID__` yer tutucusu dururken) ağ öncelikli + çalışma-zamanı `_framework` önbelleği. `activate` eski `tontikopoly-*` önbelleklerini siler, `skipWaiting` + `clients.claim` kullanılır; kapsam dışı / `GET` dışı / `Range` isteklerine karışmaz.
  - `index.html`: `manifest` bağlantısı, `theme-color #0f766e`, mobil/iOS web-app meta etiketleri, `apple-touch-icon` ve `load` sonrası `document.baseURI` tabanlı `navigator.serviceWorker.register("sw.js", { scope })`.
  - `.github/workflows/deploy.yml`: mevcut statik `<base href="/tontikopoly/">` + `app.css?v=<sha12>` adımına ek olarak `.br`/`.gz`, `sw.js`, `404.html` dışındaki tüm yayın dosyalarının yol+içerik SHA-256 parmak izini (`pwa=<sha12>`) ve tam dosya listesini `sw.js` içindeki `"__TONTIK_BUILD_ID__"` ve `/* __TONTIK_PRECACHE__ */` yer tutucularına yazar; zorunlu PWA dosyası eksikse adım hata verir.
- **5) Canlı `Servet Tablosu`:**
  - `Core/Models/WealthBreakdown.cs` → `BoardWealthEntry(PlayerId, PlayerName, Balance, PropertyValue, PropertyCount)` (`Total = Balance + PropertyValue`); `Core/Services/WealthCalculator.cs` → `CalculateBoardStanding(players, properties)`: `OzelKare` hariç sahip olunan mülklerin **`Price`** toplamı (ipotekli olsa da tapu fiyatı; ev/konak ve tasfiye %’leri dahil değil), `Total` azalan → `Balance` azalan → tam eşitlikte oturma sırası. Mevcut `Calculate` (Yıldırım/Miras net servet) değişmedi.
  - `WealthTable.razor`: `BoardRows` verildiğinde 4 sütunlu kompakt tablo (`Oyuncu · Nakit · Mülk · Toplam`), aksi hâlde mevcut tasfiye tablosu. `GameScreen`’de oyuncu şeridi ile sekmeler arasında **`Servet Tablosu`** paneli her modda görünür ve `RefreshWealth()` (`OnInitialized` + her `Session.Changed`) ile canlı yenilenir.
- **6) Açık / koyu tema düğmesi:**
  - `index.html` erken `<head>` betiği `localStorage["tontik-theme"]` (`"light"`/`"dark"`) değerini stil öncesi `<html data-theme>`’e uygular; açılış ekranı da açık/koyu değişkenleri izler. Kayıt yoksa `data-theme` yoktur ve `app.css` içindeki `prefers-color-scheme` sistemi izler.
  - `app.css`: `color-scheme` + `:root[data-theme="dark"]` paleti (`:root:not([data-theme="light"])` medya sorgusuyla aynı değerler; iki blok yan yanadır, birlikte güncellenir).
  - `window.tontik.theme` (`getState`, `setPreference`, `subscribe` → abonelik no, `unsubscribe`): sistem `matchMedia` değişimini ve diğer sekmenin `storage` değişimini `GameScreen.OnThemeChanged(bool)`’a bildirir. `GameScreen` üst çubuğundaki ilk düğme küçük güneş/ay simgeli **Açık / Koyu** geçişidir (`aria-pressed`, Türkçe `aria-label`/`title`); `Dispose` aboneliği kaldırır.
  - **Doğrulamada yakalanan gerçek hata:** `aria-pressed="@_isDark"` (`bool`) Blazor tarafından `false` iken özniteliği kaldırıyor / küçük harf `"true"` üretmiyordu; `aria-pressed="@(_isDark ? "true" : "false")"` ile açık metin yapıldı (`36ecf8b`).
- **7) Kazanan kutlaması (kullanıcının açık ses isteği — `CLAUDE.md`’ye istisna olarak işlendi):**
  - Hem Klasik (`EndSessionAsync`) hem Yıldırım/Miras (`FinishModeSessionAsync`) tek huni olan `SaveMemoryAndResetAsync(memory)` girişinde, **yalnızca `memory.EffectiveWinnerIds.Count > 0` ise** `tontik.celebrate` çağrılır (“Kazanan yok”ta çağrılmaz). Efekt hatası anı kaydını/indirmeyi asla engellemez.
  - Zamanlayıcı JS’tedir: **`2000 + Math.floor(Math.random() * 4001)` ms (2.000–6.000 ms, sınırlar dahil)**; bekleyen kutlama varken yinelenen çağrı `-1` döner. `PrepareNewSession` kurulum ekranına geçirip `GameScreen`’i kaldırsa da `setTimeout` iptal olmaz; kayıt/indirme gecikmeyi beklemez.
  - Konfeti: harici paket yok; `canvas.tontik-confetti` (`pointer-events:none`), uygulama paletinden parçacıklar, ~2,7 sn sönümlenip kendini kaldırır (`prefers-reduced-motion`’da daha az parçacık / ~1,1 sn).
  - Ses: `AudioContext` yalnızca kullanıcı hareketinde (`pointerdown`/`keydown`/`touchend` ve `celebrate` anında) açılır; ana kazanç **0,085** ile yumuşak do-majeör arpej (C5–E5–G5–C6, ~0,75 sn, yumuşak saldırı + üstel sönüm), osilatörler bitince bağlantıları kesilir. Otomatik ses engellenirse sessizce geçilir.
- **Belgeler:** `README.md` (TR + EN) ve `CLAUDE.md` yukarıdaki davranışlarla güncellendi. Yeni proje/klasör/NuGet/npm bağımlılığı yok; `GameState` şeması/sürümü (`3.2`), `template-v1`, `state-v3`, anı biçimi ve #1 akışı korunmuştur.
- **Doğrulama sonucu (tamamı yeşil — geçici koşu `48052889575`, `3ceb28c` / ürün kodu `36ecf8b` ile aynı):**
  - **Derleme:** `dotnet build TontikMonopoly.sln -c Release -p:TreatWarningsAsErrors=true` → **0 uyarı / 0 hata**; publish de `-warnaserror` ile geçti.
  - **Motor (geçici konsol):** **228/228** (PR #5’in 168 regresyonu + 60 yeni denetim: `GameData.TrCulture`/`Tl`/`SignedTl`/`RatioText` `en-US` altında da `tr-TR`; büyük tutarlı şablonla ekleme, başlangıç, Miras hedefi, geçiş + undo, `+2.300`/`-1.200` banka, transfer, Kodes `1.100`, devir `2.500`, inşa `1.500`, iade `750`, ipotek `+1.250`, kaldırma `-1.375`, Miras %80 Kamu Fonu satışı `2.000`, Uğrak `1,5 kat`, Nasip 16 `1 × 1.250 = 1.250 TL`, en-US binlik yok; `CalculateBoardStanding` tapu fiyatı / ev hariç / ipotekli tam fiyat / eksi bakiye / eşitlikte nakit ve oturma sırası / `OzelKare` hariç / Yıldırım net servet `7.670` ≠ tapu toplamı `7.560`; `M3` oyuncular toplamı; `M7` `EffectiveWinnerIds`).
  - **Aşama A — Madde 1:** `item1.mjs` (değişiklik öncesi `48045859440` + değişiklik sonrası `48052889575` içinde) geçti; #1 koduna dokunulmadı.
  - **Aşama B — PR #5 E2E + yerleşim:** **51/51 E2E** (önceki 49 + oyunda `Servet Tablosu` ve üst çubukta tema düğmesi varlığı), **55/55 yerleşim** (320–1920 px, açık/koyu; kurulum, düzenleyici, oyun sekmeleri, yeni panel/tablo/düğme dahil), konsol/sayfa/HTTP hatası **0**.
  - **Aşama C — Madde 2–7 + PWA (`en-US` tarayıcı, varsayılan otomatik-ses ilkesi):** **78/78**:
    - **#2:** Miras `2.500 / 3.000 / 4.000 TL`; şablon `12.500 / +1.250 / 1.100 TL`; kurulum ve üst şerit tam `"12.500 TL"`; geçiş `13.750 TL`; Kodes `"1.100 TL Öde"` → `11.400 TL`; `+2.300` → `16.050 TL`; mülk modalı `2.500 / 1.500 / +1.250 / +1.875 TL`; kira seçeneği ve açıklaması `Uğrak 1,5 kat` (`50 × 1,5 = 75 TL`); günlük `tr-TR`; tüm gövdede `\d,\d{3} TL` ve `1.5 kat` yok.
    - **#3:** Emlak başlığı canlı `Sahipli mülk: 0 / 40` → `1 / 40` → `2 / 40` → `4 / 40` (Mert 2 + Ayşe 2) → sahipsiz bırakınca `3 / 40`.
    - **#5:** Başlık tam `Servet Tablosu`, sekmelerin üstünde; Mert’in `2.500` tapusu `%75` (`1.875`) değil `2.500`; iki tapu `2.560`; ev kurunca nakit `9.900`, mülk yine `2.560`; ev satışı `10.650`; id3 ipotek sonrası `10.680` nakit, mülk yine `2.560`; Ayşe 2 Uğrak `400`; `+5.000` sonrası Mert `18.240 TL` ile Ayşe’yi (`16.450 TL`) geçip 1. sıraya canlı çıktı.
    - **#6:** kayıt yokken açık → koyu sistem değişimi `--bg` + düğme etiketi/`aria-pressed` ile canlı izlendi; koyu sistemde Açık seçimi sistemi ezdi ve `localStorage`’a yazıldı; yeniden yüklemede korundu; Koyu seçimi açık sistemde korundu; `Yeni Oturum` sonrası kurulum ve yeni tahta koyu kaldı; tercih temizlenince sisteme döndü.
    - **#7:** Klasik’te kazanan (Mert) seçilince anı indirildi, kurulum 2 sn alt sınırından önce açıldı; ardından `setTimeout` **2.000–6.000 ms** aralığında ve konfeti planlanan gecikmeyle göründü, ≥4 WebAudio osilatörü çaldı, kazanç **≤ 0,10**, kısa arpej, kanvas ~1–4,5 sn içinde kendini kaldırdı. **“Kazanan yok”** bitişinde 6,3 sn boyunca zamanlayıcı/konfeti/osilatör artışı olmadı. **Yıldırım 2 tur tasfiyesinde** de aynı gecikme/konfeti/kısık-kısa ses/temizlik denetimleri geçti ve anıda `finalWealth` + `winnerIds` yazıldı.
    - **#4:** `/tontikopoly/manifest.json` (`Tontikopoly`, `standalone`, `#0f766e`, alt yol `start_url`/`scope`, `apple-touch-icon`); 192×192 ve 512×512 PNG’ler gerçek piksel boyutlarıyla yüklendi; `sw.js` `/tontikopoly/` kapsamında aktif + `controller` sağlandı, yer tutucular yayında dolduruldu; yayımlanan tüm sıkıştırılmamış dosyaların (`expected-assets.json`, eksik **0**) tamamı Cache Storage’da doğrulandı; **`context.setOffline(true)` altında yeni sekme** uygulamayı + kayıtlı oturumu (`12.500 TL`) + `Servet Tablosu`nu hatasız açtı, çevrimdışı `reload()` ve `?cevrimdisi=1` gezinmesi de geçti.
  - **Süreç notları:** Ara koşulardaki kırmızılar test tarafı düzeltmeleriydi (YAML girintisi; Miras %80 satış beklentisi `2.000 TL`; motor M5’te 3 sahipli mülk; grupta ev varken ipotek kuralı için önce ev satışı; Kira Hesaplayıcı’da 3. `<select>` = `nth(2)`; `@page "/"` dışındaki `/index.html` adresinin `NotFound` olması nedeniyle çevrimdışı ikinci gezinmenin `reload` + sorguyla sınanması) ve tek ürün düzeltmesi yukarıdaki `aria-pressed` idi. Sandbox dışa ağ izin listesinde `results-receiver.actions.githubusercontent.com` olmadığından `gh run view --log` ZIP indirmesi EOF verir; sayımlar `gh run watch` ek açıklamalarından alınmıştır. Geçici iş akışı (`tmp-verify.yml`) ve tüm geçici koşular (`48050836866`, `48051051143`, `48051234004`, `48051750718`, `48052216894`, `48052889575`) teslimde kaldırılmıştır.

### Özelleştirilebilir tahta şablonları (2026-12-06)

Kullanıcı isteği: *"tüm bu yerleri özelleştirilebilir yap herkes kendine özel tontikopoly yapsın"* (ve README'de "Kütahya temalı" yerine **"özelleştirilmiş / customized"** denmesi; README düzeltmesi PR #4 / `58d82c7` ile canlıya alındı, Pages koşusu `48032897811` başarılı). Yeni proje/klasör/paket eklenmedi; mevcut `Core/Models`, `Core/Services`, `Web/Components`, `Web/Services` genişletildi.

**Teslim:** **PR #5** (`https://github.com/omermy09/tontikopoly/pull/5`) `MERGEABLE / CLEAN` doğrulanıp squash ile `main`'e alındı: **`64ce802a93b929e37374429f368e39e67b7ad711`** (`64ce802`). GitHub Pages Actions koşusu **`48040225460`** build + deploy **success** (canlı: `https://omermy09.github.io/tontikopoly/`). `main` ağacında geçici doğrulama dosyası yok; 6 geçici doğrulama koşusu silindi.

- **Model ve sınırlar (`GameData` tek varsayılan kaynak olmaya devam eder):**
  - `Models/GameSettings.cs`: `StartMoney`, `PassStartBonus`, `KodesFine` (varsayılanlar `GameData`'dan; `Normalize()` sınırlara kırpar).
  - `Models/GameTemplate.cs`: `Type = "TontikopolySablon"`, `Name`, `Settings`, `Properties (40)`, `NasipCards (16)`, `KamuFonuCards (16)`.
  - `GameData` şablon sabitleri: ad uzunlukları (tahta 40, kare **64** — varsayılan en uzun kare adı 51 karakter: *Şehit Savcı Mehmet Selim Kiraz İmam Hatip Ortaokulu*; kart başlığı 80, kart metni 400); başlangıç 100–100.000 TL; geçiş ve Kodes çıkış bedeli 0–10.000 TL; tapu/kira/kart tutarları 0–1.000.000 TL; hizmet zar çarpanı 1–100; `IsFeeSquare(id)` (4 Tellidede bağışı, 38 Lüks Vergisi). `MirasMaxTargetWealth` özel başlangıç paralarını kapsaması için 100.000 → **500.000 TL** (yukarı uyumlu); alt sınır `GameEngine.MirasMinTargetWealth = max(1600, StartMoney + 100)`.
- **Tek doğrulama kapısı — `Core/Services/TemplateRules.cs` (`Core`'un UI/JS bağımlılığı yok):**
  - `CreateDefault`, `Clone`, `Normalize`, `FromState`, `IsCustomized`, `PropertyDiffersFromDefault`, `CardDiffersFromDefault`, `ResetProperty`, `ResetCard`, `TryParseImport`, `NormalizeHex`, `FileSlug`.
  - `Normalize`: eksik/boş adları varsayılanla doldurur, tutarları kırpar, geçersiz rengi varsayılana çevirir ve **yapısal kimlikleri (`Id`, `Type`, `Color`, `ActionType`, `TargetPosition`) her zaman `GameData`'dan alır**; renk grubu üyelikleri, eşit inşa ve kart eylemleri bozulamaz. `FromState` sahiplik/yapı/ipotek taşımayan temiz kopya çıkarır.
  - `GoToStart` kartları (`MoneyAmount == 200` bırakılmışsa) kayıtta/içe aktarmada `PassStartBonus` ile otomatik eşitlenir; kart editöründe ayrıca "Geçiş bonusuyla eşitle" kısayolu vardır.
  - `TryParseImport`: `JsonDocument` ile kökü ayırt eder — **`TontikopolySablon`**, **`TontikArchive` / `SessionMemory` (`state`)** veya **ham `GameState`** kabul edilir; arkadaşın oturum yedeğinden de yalnızca tahta çıkarılır. Geçersiz/tahtasız JSON anlaşılır Türkçe hatayla reddedilir.
- **Motor (`GameEngine`) ve durum (`GameState.Version = "3.2"`):**
  - `GameState` artık `BoardName`, `Settings`, `NasipCardSet?`, `KamuFonuCardSet?` taşır; eski `state-v3` / v3.1 JSON'larında bu alanlar yoksa `LoadState` varsayılanlarla onarır, mevcut deste sırasını koruyup metin/tutarları ana setle eşitler (`SyncDeckWithSet`), bozuk kare kimliklerini `GameData` sırasına oturturken sahiplik/yapı/ipoteği korur.
  - `StartMoney`, `PassStartBonus`, `KodesFine`, `MirasMinTargetWealth`, `GetCardSet(type)`, `CaptureTemplate()`, `ApplyTemplate()`, `ResetTemplateToDefault()`, `IsTemplateCustomized` eklendi. `AddPlayer`, `StartSession`, `ResetRuntimeState`, `PassStart`, `PayKodesFine`, `DrawCard` (deste yenileme), `CreateNewState` artık aktif şablonu kullanır; kira ve servet zaten `State.Properties` örneklerinin kendi alanlarından hesaplanıyordu.
  - `ApplyTemplate` **oturum sürerken reddedilir** (oyun ortasında tapu/kira değişmez); kurulumda oyuncuları koruyup bakiyeleri yeni başlangıç parasına eşitler, Miras hedefini alt sınıra çeker, undo yığınını temizler ve `GameActionType.TemplateChanged` günlüğü yazar. `PrepareNewSession` aktif tahta şablonunu koruyarak yalnızca oyun içi durumu sıfırlar.
- **Kalıcılık ve paylaşım (`Web/Services/GameSession.cs`):**
  - IndexedDB **`template-v1`** anahtarı cihazın kayıtlı şablonunu tutar (`SavedTemplate`). Açılışta süren oturum varsa kendi `state-v3` kopyasına dokunulmaz; kurulum ekranındaysa kayıtlı özel şablon korunur/uygulanır.
  - `ApplyTemplateAsync` hem oturuma uygular hem `template-v1`'e yazar (yazma hatası `StorageError` şeridinde görünür). `ExportTemplateAsync` `tontikopoly-sablon-<slug>-yyyyMMdd.json` indirir (`DownloadAsync` üzerinden yedek takibi de çalışır). Oturum/anı JSON'ları `GameState` içinde tahtayı zaten taşır.
- **Arayüz:**
  - `SetupScreen`: **Tahta Şablonu** paneli (tahta adı, `Özelleştirilmiş / Varsayılan` rozeti, başlangıç · geçiş · Kodes özeti, **Tahtayı Özelleştir**, **Şablon Yükle**, **Şablonu İndir**, özel ise **Varsayılana Dön**). Miras hazır hedefleri özel başlangıç parasının altındakileri süzer (hiç kalmazsa `2 × başlangıç` önerilir) ve `min` `Engine.MirasMinTargetWealth`'e bağlandı; tur ipucu geçiş bonusunu şablondan yazar.
  - `Components/TemplateEditor.razor`: taslak üzerinde çalışan düzenleyici (**Kaydet ve Uygula** / kirli kapanışta onaylı **Vazgeç**). Sekmeler: **Kareler (40)** (tahta sırası, satır içi hızlı ad girişi, tür çipleri, arama ad/numara, *Yalnızca değiştirilenler*, `Özel` rozeti, satır içi açılır detay ve tek kare sıfırlama), **Nasip (16)**, **Kamu Fonu (16)** (başlık + açılır metin/tutar + tek kart sıfırlama), **Genel & Paylaş** (tahta adı + 3 temel tutar, şablon/yedek yükle, taslağı JSON indir, tümünü varsayılana döndür). Alt bilgi değişen kare/kart/genel sayısını gösterir.
  - `Components/TemplatePropertyFields.razor`: türe göre alanlar (Arsa: fiyat, ev/konak maliyeti, boş/tam set/1–4 ev/konak kirası; Uğrak: fiyat + 1–4 kira; Hizmet: fiyat + 2 çarpan; bağış/vergi karesi: tutar; tüm kareler: ad + renk seçici/hex), canlı ipotek / kaldırma / Kamu Fonu satış özeti ve kural notu.
  - `Components/TemplateCardFields.razor`: başlık, masada okunan metin, eyleme göre tutar alanları (para / oyuncu başı / ev+konak), canlı kural açıklaması, hedef kareli kartlarda güncel hedef adı ipucu.
  - Diğer uyumlar: `PlayersTab` geçiş etiketi `Engine.PassStartBonus` ve Kodes ödeme düğmesi `Engine.KodesFine` (eskiden "50 TL Öde" sabitti); `GameScreen` mod bilgi satırı `Engine.PassStartBonus` (eskiden "+200 TL" sabitti), marka alt yazısı özel tahta adı + null-güvenli içe aktarma; `EmlakTab` özel kare modalında bağış/vergi tutarı, geçiş bonusu ve Kodes bedeli + `PriceLabel` bağış/vergi tutarı; renk adları `Web/Services/ColorNames.cs`'de ortaklaştı; `LogList` `"Şablon"` etiketi; `GecmisTab` anı rozetlerinde özel tahta adı; `app.css` `.template-summary` ve `.tpl-*` stilleri (≤700 px'de tam ekran `100dvh` editör, yatay taşmasız grid'ler).
- **Belgeler:** `README.md` TR + EN bölümlerine *Kendi Tontikopoly'nizi yapın / Build your own Tontikopoly*, düzenleyici özellik maddesi, Miras 500.000 TL üst sınırı ve "kurallar varsayılan şablon değerleridir" notu eklendi; `CLAUDE.md` §3/§4/§7 şablon mimarisi ve korunan yapısal üyeliklerle güncellendi. `src/` ve `README.md` yasak terim taraması temiz (`CLAUDE.md` içindeki yalnızca mevcut yasak listesi tablosu eşleşir).
- **Doğrulama sırasında yakalanıp düzeltilen gerçek hatalar:**
  1. **Normalleştirme idempotent değildi:** Varsayılan en uzun kare adı *"Şehit Savcı Mehmet Selim Kiraz İmam Hatip Ortaokulu"* **51 karakter**; `MaxSquareNameLength = 48` iken `CreateDefault()` (fallback döndüren yol) tam adı, ikinci `Normalize` ise 48'e kırpılmış adı üretiyor ve **varsayılan tahta "Özelleştirilmiş" görünüyordu**. Sınır **64** yapıldı, `CleanText` fallback'i de sınırlayacak şekilde idempotent yazıldı (`Normalize(Normalize(x)) == Normalize(x)` varsayılan, özel ve bozuk girdide testlendi) ve zar çarpanı kırpması yalnızca `KamuHizmetti` karelerine uygulandı.
  2. **Arayüzde iki sabit tutar sızıntısı:** `PlayersTab` Kodes düğmesi **"50 TL Öde"** ve `GameScreen` mod bilgi satırı **"(+200 TL)"** sabitti; ikisi de `Engine.KodesFine` / `Engine.PassStartBonus`'a bağlandı.
  3. **Mobil Emlak yatay taşması (≤700 px):** `.game-grid` mobilde `grid-template-columns: 1fr` (örtük min-content) kullanıyordu; kira hesaplayıcıdaki `<select>` içinde varsayılan 51 karakterlik okul adı + `" · sahipsiz"` seçeneği sütunu ~569 px min-content genişliğe zorluyordu (320 ve 390 px'de sayfa taşması; >700 px'de sütun zaten geniş olduğu için görünmüyordu). Mobil sütun `minmax(0, 1fr)` yapıldı; `.text-input`, `.panel`, `.group` için `min-width: 0` (ve `max-width: 100%`) eklendi — 64 karaktere kadar özel kare adları için de korur.
  4. **Pages soğuk açılışında köke 3 tahmini 404 isteği:** `index.html`'deki statik `<base href="/" />` etiketini tarayıcının **preload scanner**'ı satır içi betik `/tontikopoly/` olarak güncellemeden okuyup `/css/app.css` ve `/_framework/*.js` için köke istek atıyordu (gerçek yüklemeler `/tontikopoly/` altından başarılı olduğu için uygulama çalışıyor ama konsol/ağ 404 görüyordu). `.github/workflows/deploy.yml` içindeki mevcut yayın dönüşüm adımı artık Pages çıktısında `<base href="/tontikopoly/" />` + `app.css?v=<sha256-12>` birlikte yazar (`404.html` bundan sonra kopyalanır); kaynak `index.html` ve çalışma-zamanı betiği yerel/farklı alt yollar için korunur.
- **Ara koşulardaki diğer kırmızılar test tarafındandı:** Motor testi `UndoLast` sonrası eski `Player` nesne referansını okuyordu (canlı durum `GetPlayer(id)` üzerinden okununca düzeldi) ve `Id = 999` verilen karenin fiyat kırpmasını bekliyordu (motor bilinmeyen kimliği doğru biçimde yok sayıp varsayılan kareyi üretiyordu; iki senaryo ayrıldı). Tarayıcı testinde `.badge` CSS `text-transform: uppercase` nedeniyle `innerText` büyük harf döndürüyordu (`textContent` kullanıldı) ve Emlak sekmesindeyken yalnızca Oyuncular sekmesinde bulunan `.big-balance` bekleniyordu (her sekmede görünen üst şerit `.player-card .balance` okundu).
- **Kesin doğrulama (geçici GitHub Actions koşusu `48039605016`, tamamen yeşil):**
  - `dotnet build TontikMonopoly.sln -c Release -p:TreatWarningsAsErrors=true` → **0 uyarı / 0 hata**.
  - `/tmp` altındaki geçici konsol motor testi → **168/168**: varsayılan kira/set/ipotek/deste/geri alma regresyonu; 40 kare + temel tutar + kart özelleştirme; `GoToStart` geçiş eşitlemesi; özel fiyat/ev/tam-set/Uğrak/hizmet kiraları ve servet hesabı; özel kart türlerinin önizleme/uygulaması; deste tükenince **özel ana setten** yenileme; oturum içi şablon kilidi; `PrepareNewSession`'da şablon korunumu ve bakiye/tapu sıfırlama; anı/oturum kopyası yalıtımı (ikinci şablon eski anıyı etkilemiyor); alanları olmayan **v3.1 JSON geçişi** (sahiplik korunur); bozuk/sınır dışı/bilinmeyen kimlikli şablon ve durum onarımı; geçersiz JSON/dizi/boş nesne/geçmiş arşivi reddi; `Normalize` idempotansı; `FileSlug` / `NormalizeHex`; 5.000 TL başlangıçta Miras alt sınırı 5.100 TL ve Yıldırım son tur kilidi + tasfiye.
  - Release `dotnet publish` + deploy ile aynı `base` / CSS parmak izi dönüşümü, `/tontikopoly/` alt yolunda headless Chrome E2E → **49/49**: kurulum paneli, kirli **Vazgeç** reddi/kabulü, 7 kare satır içi ad + arsa fiyat/kira detayı + canlı ipotek özeti + bağış tutarı + Nasip 15 metin/tutar + genel tutarlar, numarayla arama (`11`), Uğrak tür filtresi, *Yalnızca değiştirilenler*, gerçek **taslak JSON indirme** (dosya adı + `GoToStart` 250 eşitliği), kaydet/uygula, **sayfa yenileme + `template-v1` kalıcılığı**, oyuncuların 2.000 TL başlaması, Miras `min=2100`, Yıldırım 10 tur başlangıcı, başlıkta tahta adı, bankacı **+250 TL** geçişi ve para+tur geri alma, **75 TL Öde** Kodes düğmesi ve bakiyesi, Emlak'ta özel ad / 120 TL bedel / 60 TL inşa / **20 TL özel tam set kirası** tahsilatı / bağış karesinde 150 TL notu, **oturum JSON** içinde `boardName`/`settings`/`properties`/`nasipCardSet`/`kamuFonuCardSet` denetimi, yeni oturumda korunum, **Varsayılana Dön** (1.500 TL), indirilen şablon JSON'unu ve **oturum yedeğinden şablon çıkarmayı** dosya seçiciyle geri yükleme, tahtasız JSON hatası ve mevcut şablonun korunması, **konsol / sayfa / HTTP hatası 0**.
  - Yerleşim denetimi → **55/55**: 320–1920 px (10 genişlik × açık/koyu kurulum; editör liste, 320 px arsa detayı, 320 px kart detayı, Genel sekmesi; Oyuncular/Emlak/Kartlar/Günlük sekmeleri 320/390/768/1080/1280/1920 px) yatay sayfa/panel/kutu taşması yok.
  - Geçici iş akışı dosyası ve geçici Actions koşuları teslim öncesi kaldırıldı; depoda kalıcı test dosyası bırakılmadı (önceki sürümlerle aynı kural).

### README eklendi (2026-12-06)

- Kullanıcı isteğiyle köke iki dilli **`README.md`** eklendi: önce **Türkçe**, altta **English**. Sade dille ürün tanımı, canlı bağlantı, hızlı başlangıç, Klasik/Yıldırım/Miras tablosu (tur sayacı, net servet formülü, %75/%50 ve %80/%125 oranları, eşitlik akışı), Monopoly kuralları (satın alma/açık artırma yok, kira, eşit inşa, ipotek +%10 işlem ücreti, Kamu Fonu satışı, Kodes ve 2 çıkış kartı, Nasip 6–8/11 ve Kamu Fonu 5, vergiler, Ücretsiz Otopark, manuel iflas), sekmeler/özellikler, IndexedDB + JSON yedekleme ve gizlilik notları ile kısa teknik/çalıştırma bilgisi yer alır. Her iki dilde de zorunlu terminoloji korundu (yasaklı terim taraması temiz). Yalnızca dokümantasyon değişti; kaynak koda dokunulmadı. Kullanıcı düzeltmesiyle TR/EN metindeki "Kütahya temalı / Kütahya-themed" ifadesi kaldırılıp **"Özelleştirilmiş / Customized"** olarak değiştirildi.

### Masaüstü taşma + eski CSS önbelleği düzeltmesi (2026-12-06)

Canlı sitede tam ekranda oyuncu kartı butonlarının (`Başlangıçtan Geçti`, `+10…+500`, `Çıkış Kartı Ver`) kartın sağından taşması ve kurulumdaki mod butonlarının ham görünmesi iki ayrı kök nedenden çıktı:

1. **Grid örtük minimum genişliği (tam ekranda ~1000–1400 px):** `.player-grid` 3 sütuna düştüğünde kart ~310–370 px oluyor. `.player-panel` (`display: grid`) örtük sütunu `auto` min-content ile boyutlandığı için kırılmaz en uzun buton (`white-space: nowrap` geçiş butonu) iç sütunu karttan genişletiyor; `width:100%` satırların tamamı sağdan taşıyordu. Yarım ekranda 2/1 sütuna düşüp kart genişlediği için görünmüyordu. Çözüm: `.player-panel`, `.quick-row`, `.action-grid(.two-col)` sütunları `minmax(0, 1fr)` yapıldı; `.player-panel`/`.player-panel-head`/`.name-input` `min-width: 0`; `.btn` `max-width: 100%`; `.action-grid .btn` `white-space: normal` ve iki sütunda dar yatay dolgu; `.player-grid`/`.form-grid` `minmax(min(100%, …), 1fr)`; üst şerit `minmax(240px, 1fr)`.
2. **Tarayıcıda eski `app.css`:** `index.html` içindeki `css/app.css` bağlantısında sürüm/parmak izi yoktu; Blazor DLL'leri parmak izli olduğundan hemen yenilenirken CSS eski önbellekten gelebiliyordu (mod seçicileri ham buton, `Net Servet` büyük stilsiz yazı, bankacı rozeti eski turkuaz renkteydi). Çözüm: `.github/workflows/deploy.yml` içine publish sonrası `app.css` SHA-256 kısa özetiyle `href="css/app.css?v=<12-hex>"` yazan adım eklendi (`404.html` bu işlemden sonra kopyalanıyor). Her yayında CSS önbelleği kendiliğinden kırılır.
3. **Küçük görsel iyileştirme:** `.mode-option` için `appearance: none`, hover ve `focus-visible` durumları eklendi.
4. **Doğrulama:** Önceki taşma kontrolü yalnızca 375 px mobilde yapıldığı için bu durum kaçmıştı. Yeni `layout-audit` (metin/kültür bağımsız, piksel ve `getComputedStyle` tabanlı) **189/189**: 1920/1440/1280/1152/1080/1024/900/768/700/390/320 px; kurulumda 3 mod; 24 karakterli uzun isimlerle 3 oyunculu Miras ve 6 oyunculu Yıldırım; her `.player-panel` için `scrollWidth <= clientWidth` ve her buton/input'un sağ kenarı ≤ kart sağ kenarı; Emlak modalı/Kartlar/Günlük 1280/1080/768 px; `.net-worth` 12.16 px, `.banker-badge` `--warn`, `.mode-option` `border-radius: 14px` ve aktif arka plan farkı doğrulandı. Geçici doğrulama araçları ve geçici Actions koşuları teslimde silindi.

### Oyun modları (2026-12-06)

> **2026-12-08 güncellemesi:** Miras tur sonu hedef bitişi artık **elle tasfiye/eşitlik onayı beklemeden otomatik** tamamlanır (`PendingFinish.AutoFinish = true`; tepede tam eşitlikte ortak kazananlarla `"X & Y kazandı! Hedefe ulaştı"`); manuel **Oturumu Bitir** penceresinde Miras net servet gösterip en yükseği önerir, Klasik/Yıldırım nakit gösterir. Aşağıdaki “Miras” ve “Eşitlik” maddelerindeki elle onay/uzatma anlatımı güncel sürümde **yalnızca Yıldırım** için geçerlidir; ayrıntı en üstteki güncel bölümdedir.

Kullanıcı isteğiyle mevcut serbest akış **Klasik** mod olarak korundu; yanına süreli **Yıldırım** ve hedefli **Miras** modları eklendi. Yeni klasör/proje açılmadı; `Core/Models` + `Core/Services` ve mevcut Razor bileşenleri genişletildi.

- **Mod seçimi (`SetupScreen`):** Klasik / Yıldırım / Miras. Yıldırım'da hazır **10 / 15 / 20** + serbest tur (`2–99`, varsayılan **15** — herkes eşit sayıda oynar; 3–4 kişide ~30–45 dk). Miras'ta hazır **2.500 / 3.000 / 4.000 TL** + serbest hedef (`1.600–100.000`, varsayılan **3.000 TL**). Oturum sürerken mod değiştirilemez (`SetModeOptions`).
- **Tur takibi (kullanıcı kararı):** Sıra çubuğu yok. İlk sıradaki oyuncu **bankacı / tur sayacı**dır (`State.FirstPlayerId`). Oyuncu kartındaki **"Başlangıçtan Geçti (+200 TL)"** butonu (`GameEngine.PassStart`) bankacıda **"· Turu İlerlet"**, son turda/hedef aşıldığında **"· Turu Bitir"** olur. Yalnızca bankacının geçişi turu ilerletir; genel hızlı `+200` turu ilerletmez. **"Başlangıç Noktasına İlerle" (`GoToStart`) kartı** da bankacıya uygulanırsa aynı işlem içinde turu ilerletir.
- **Geri alma:** Geçiş işlemleri undo yığınındadır; `UndoSnapshot.AdvancesRound` ile son işlem tur ilerlettiyse üstteki mod şeridinde ve bitiş modalında **"↶ Geçişi / Son Geçişi Geri Al"** kısayolu çıkar (para + tur + bekleyen tasfiye birlikte geri döner).
- **Net servet (`WealthCalculator` + `ModeRules` + `WealthBreakdown`):**
  - Formül: `Net Servet = Bakiye + Mülk değeri + Ev/Konak değeri − İpotek kaldırma bedeli` (küsuratlar `Math.Ceiling` ile yukarı yuvarlanır).
  - **Yıldırım:** mülk **%75**, ev/konak **%50** (oyundaki satış değeri).
  - **Miras:** mülk **%80**, ev/konak kademe başına **%125** (50→63, 100→125, 150→188, 200→250 TL; konak = 5 kademe) — inşaatı teşvik eder. Miras'ta **Kamu Fonu'na satış da %80**'dir; **oyun içi ev/konak satış iadesi her modda %50 kalır** (kur-sat ile sınırsız para üretilemez).
  - Modlu oyunlarda üst oyuncu şeridinde ve Oyuncular sekmesinde canlı **Net Servet** gösterilir; Miras'ta hedef oranı ince ilerleme çubuğuyla görünür.
- **Bitiş ve eşitlik:**
  - **Yıldırım:** 1→…→`TargetRounds` (son turda **"Son tur!"** şeridi); bankacı son geçişi yapınca `PendingFinish` hesaplanır.
  - **Miras:** Hedef tur ortasında aşılınca oyun durmaz, **"Hedef aşıldı — tur sonu bekleniyor"** şeridi çıkar. Bankacı geçişinde (tur sonu) hedefi hâlâ geçenler arasında en yüksek net servet kazanır; kimse hedefte değilse oyun sürer.
  - `State.PendingFinish` (`ModeFinishSummary`) `GameState` içindedir → **sayfa yenilemeye/JSON'a dayanıklıdır**; açıkken diğer oyun işlemleri kilitlenir (`FinishLock`), yalnızca tasfiye, uzatma veya geri alma yapılabilir.
  - **Eşitlik:** Tepede eşit net servet varsa **"1 Tur Daha Devam"** (`IsOvertime = true`; sonraki her tur sonunda artık hedef şartı aranmadan tek lider kazanır) veya **"Beraberlikle Tasfiye Et ve Bitir"** seçenekleri çıkar. Beraberlikte `SessionMemory.WinnerId = null`, `WinnerIds` dolu, `WinnerName = "X & Y (Beraberlik)"` olur; eski kayıtlar `EffectiveWinnerIds` ile uyumludur.
  - **Tasfiye (`LiquidateAndEndSession`):** Tüm mülkler Kamu Fonu'na döner (`OwnerId=null`, yapı/ipotek sıfırlanır), bakiyeler net servet olur, her oyuncunun dökümü günlüğe yazılır. `WealthBreakdown.OwnedPropertyLabels` tasfiye öncesi mülk özetini anıda korur. Üstteki **manuel "Oturumu Bitir"** tasfiye yapmaz ve `FinalWealth` üretmez (anıda canlı mülk özeti kalır).
- **Ortak UI:** `WealthTable.razor` şeffaf döküm tablosunu hem bitiş modalında hem `GecmisTab` anı detayında basar; anı kartında mod rozeti (`GameModeLabels.Summary`) gösterilir. `GameScreen.SaveMemoryAndResetAsync` manuel bitiş ve tasfiye bitişindeki anı kaydetme/indirme/fotoğraf taşıma tekrarını tek noktada toplar.
- **Doğrulama:** Sandbox'ta .NET SDK/NuGet erişimi olmadığı için geçici bir GitHub Actions iş akışıyla (`-warnaserror` derleme, `/tmp` altında geçici konsol testi **50/50**, publish + `playwright-core` + headless Chrome uçtan uca **36/36**: mod seçimi, tur ilerletme/geri alma, son tur şeridi, bitiş kilidi, tasfiye + JSON indirme, yenileme kalıcılığı, anı dökümü, Miras hedef/tur sonu/eşitlik/devam, 375 px mobil taşma yok, konsol hatası yok) doğrulandı; geçici doğrulama dosyaları teslimde kaldırıldı.
  - **Ara koşulardaki kırmızı işaretler (#1–#6) uygulama hatası değildi:** #1–#2'de `m4` test senaryosunun beklenen sayısı yanlıştı (iki oyuncu da 3.200 TL'de kaldığı için motor doğru biçimde eşitlik verdi); #3–#5'te tarayıcı testi isim `<input>` değerini ve WASM sayı biçimini (`1,500` / `1.500`) yanlış seçiciyle okuyordu; #6'da Ayşe'nin serveti `1.500 + 200 geçiş + 500 = 2.200 TL` iken test `2.000 TL` bekliyordu. Betik düzeltilince **#7 ve #8 tamamen yeşil** geçti (`a499e8e` ile `bb274e5` arasında `src/` farkı yok). Geçici iş akışı ve eski geçici Actions koşuları silindi; `main`'e tek temiz commit (squash) olarak alındı.

---

**Önceki kayıt (2026-12-01):** 7. aşamanın son maddesi (yeni oturumda "önceki fotoğrafları koru / yenile" akışı) tamamlandı ve doğrulandı. Altı headless Edge koşusunda **132/132** (Kartlar+Günlük 19, Geçmiş 31, IndexedDB kalıcılığı 9, fotoğraf + depolama uyarısı 24, kalıcılık + yedek hatırlatıcısı 18, fotoğraf koru/yenile 31), `dotnet build` 0 hata/0 uyarı. Fotoğraf akışı ilk kez gerçek dosyayla test edildi: **yüklenen fotoğraf ekrana yansımıyordu** (düzeltildi) ve **telefon kamerasından gelen 2–5 MB fotoğraflar 300 KB sınırı yüzünden hiç kabul edilmiyordu** (artık otomatik küçültülüyor). Ayrıca depolama yazması başarısız olduğunda artık görünür uyarı var.

### İnceleme düzeltmeleri (2026-12-01)

Dış incelemede işaretlenen konular ve tarama sırasında bulunan ek hatalar kapatıldı. `dotnet build` 0 hata / 0 uyarı.

- **Geri alınan kart çekilişi panelde kalıyordu (Web):** `GameSession`, durum değiştiğinde bekleyen kartın desteye dönüp dönmediğini kontrol eder ve döndüyse paneli kapatır. Buna ek olarak **uygulanan bir kartın geri alınması** durumu da bağlandı: `GameEngine.Undone` olayı geri alınan işlemin açıklamasını yayınlar, `GameSession.RememberAppliedCard` ile eşleşen kart yeniden `PendingCard` olur ve panel aynı kartla geri açılır (kart kaybolmaz).
- **Tam set kirası (Core):** ürün kararı olan "ipotekli üyede 1.5 kat" kaldırıldı. Resmî kural uygulanıyor: set tamamsa bir üye ipotekli olsa da **diğer boş arsalar iki kat** (`FullSetRent`) kira getirir; **ipotekli mülkün kendisi kira getirmez**. İnşa hakkı eskisi gibi ipoteksiz şartına bağlı (`OwnsFullColorSet`). `GameData.MortgagedFullSetRentPercent` silindi.
- **İsim değişikliği günlüğü:** `GameActionType.PlayerRenamed` türü, "Oyuncu" etiketi ve "Oyuncu adı 'X' → 'Y' olarak güncellendi." metni doğrulandı; motor testiyle kilitlendi (Bakiye türü kullanılmıyor).
- **Kodes çıkış kartı adedi (Core + Web):** `KodesExitCardCount` tek doğruluk kaynağı. Masadaki toplam kart sayısı `GameData.KodesExitCardTotal` (2) ile sınırlı; iki kart da oyunculardaysa üçüncü kart "masada karşılığı yok" bilgisiyle uygulanmaz, elle verme düğmesi kalkar. Kart **yalnızca Kodes'teyken** kullanılabilir. "Çıkış Kartı Ver" düğmesi, oyuncunun kartı olsa da masada kart kaldığı sürece görünür (ikinci kart verilebilir).
- **Ek - açık kart varken yeni çekim:** Uygulanmamış (veya uygulaması geri alınmış) kart panelde dururken deste kilitlenir; aksi hâlde ikinci çekim önceki çekilmiş kartı sessizce kaybettiriyordu.
- **Doğrulama:** repo dışındaki geçici konsol projesiyle **31/31** motor kontrolü (tam set + ipotek kirası, inşa şartı, çıkış kartı tavanı ve Kodes şartı, isim günlüğü, geri alma olayı/destede dönüş, Uğrak/Kamu Hizmeti regresyonu). Tarayıcıda uçtan uca: çek → uygula → geri al → panel aynı kartla geri gelir (deste 15/16); çekilişi geri al → panel kapanır (deste 16/16); iki kart da dağıtılınca "Ver" her iki oyuncudan kalkar; "Kullan" yalnızca Kodes'te görünür ve sayacı düşürür.

### Bağımsız inceleme + uçtan uca doğrulama (2026-12-01, ikinci oturum)

Paralel çalışan ikinci bir oturumda yapılan tarama ve doğrulama. Çekirdek özellik dosyalarına (GameEngine, GameData, GameSession, Player, Enums, PlayersTab, KartlarTab, GameScreen, LogList) dokunulmadı; yalnızca aşağıdaki tek düzeltme yapıldı. `dotnet build` 0 hata / 0 uyarı.

- **Düzeltme — her açılışta 404:** `index.html` içindeki `TontikMonopoly.Web.styles.css` bağlantısı, projede hiç `.razor.css` (scoped CSS) olmadığı için tarayıcı konsoluna her yüklemede 404 düşürüyordu. Boş bağlantı kaldırıldı; konsol/ağ artık hatasız.
- **Terminoloji taraması:** kaynakta `faiz/interest/kasa/chance/luck/dollar/USD/hapis/jail` geçmiyor; tek eşleşme CSS'teki "sans-serif". Terim tablosuna uygun.
- **Yapı:** 2 proje (Core + Web), 40 kaynak dosya; eski WPF/TypeScript/ASP.NET API kalıntısı yok. bin/obj dışında gereksiz dosya yok.
- **Uçtan uca (headless tarayıcı; önce izole kopyada, sonra gerçek depoda):** 3 oyuncu kurulumu → oturum → mülk devri → ipotek (+30 TL, kaldırma 33 TL) → tam set olmadan inşa engeli ("Renk grubunun tamamı…") → kira hesapla/öde → Nasip çek (hareket kartı yalnızca bilgi) → "Doğrudan Kodes'e Gir" uygula → geri al: Kodes kalkar ve **kart paneli aynı kartla geri gelir (deste 14/16)** → çekilişi geri al: panel kapanır (deste 15/16) → "Oturumu Bitir" + kazanan → anı kaydı (rozetler 3 oyuncu / 9 işlem / 1 sahipli) → yeni oturum → sayfa yenile: oturum, bakiyeler ve anı korunuyor. 375 px mobilde yatay taşma yok; konsolda hata yok.
- **Açık küçük not (değiştirilmedi):** `Home` yedek şeridi `History.Changed`'i dinlemiyor; Geçmiş'te içe aktarma/silme şeridin "içerik var" durumunu hemen tazelemez (bir sonraki oyun durumu değişiminde düzelir). Abone eklemek, "anı indirildikten sonra yeni oturum başlarken şerit yine görünür" davranışını bozduğu için bilinçli olarak geri alındı; istenirse ayrı ele alınmalı.
- **Hâlâ eksik (belgede açık maddeler):** depoda kalıcı otomatik test yok; anılarda fotoğraf tek kopya optimizasyonu ve File System Access API ertelenmiş durumda. *(PWA manifest + servis çalışanı 2026-12-08’deki 7 maddelik görevde eklendi — en üst bölüme bak.)*

### GitHub Pages yayını (2026-12-01)

Proje GitHub'a taşındı ve GitHub Pages'e (ücretsiz, public repo) yayınlandı; böylece uygulama tüm cihazlardan tek adresten açılabilir.

- **Depo:** `https://github.com/omermy09/tontikopoly` (public).
- **Canlı uygulama:** `https://omermy09.github.io/tontikopoly/` — HTTPS; kamera/galeri ve `navigator.storage.persist()` burada da çalışır.
- **Yayın akışı:** `.github/workflows/deploy.yml` — `main` dalına her push'ta .NET 10 ile `dotnet publish` yapılır, `publish/wwwroot` GitHub Pages'e yüklenir (Actions → Pages, ~1–2 dk).
- **Alt yol düzeltmesi:** Proje sitesi `/tontikopoly/` altında açıldığı için `index.html` başındaki küçük betik `<base>` yolunu bulunulan adresten türetir; localhost ve kök alan adında `/` kalır. Yerelde `/tontikopoly/` altında servis edilerek doğrulandı (uygulama açıldı, `base` doğru, başarısız istek yok).
- **Ek dosyalar:** `.gitignore` (bin/obj/publish/`.claude/settings.local.json`), `wwwroot/.nojekyll` (alt çizgili klasörler için güvenlik), `.github/workflows/deploy.yml`.
- **Doğrulama:** CI çalışması **başarılı**; canlı adreste HTML, `css/app.css`, parmak izli `blazor.webassembly`, `dotnet` runtime ve `dotnet.native`/`TontikMonopoly.*` wasm dosyaları **200**. Yayın çıktısı yerelde Release publish ile de üretildi.
- **Önemli:** Veriler cihazlar arasında **senkronize olmaz** — her tarayıcı kendi IndexedDB'sinde tutar. Cihaz değiştirmek için Dışa Aktar/İçe Aktar (JSON) kullanılır. Adres (origin) değişirse eski IndexedDB verisi görünmez; geçmeden önce yedek alınmalı.
- **Güncelleme:** Değişiklikleri `main`e push etmek yeterli; iş akışı yeniden yayınlar. Ücretsiz planda Pages yalnızca public repolarda çalışır.

## 1. Proje Nedir (kesinleşen tanım)

Tontikopoly bir **dijital bankacı + emlak defteri + kart çektirici**dir. Oyunun tamamını simüle etmez ve oyun kaydı tutmaz.

- Tahta, piyon, zar, hareket, sıra ve tur **masada** yapılır; uygulama bunları takip etmez.
- Uygulama yalnızca ihtiyaç anında kullanılır:
  - Para ekleme/düşme, bakiye takibi
  - Mülk sahipliği, ev/konak, ipotek, Kamu Fonu'na satış
  - Kira hesaplama ve tahsilatı
  - Kodes durumu ve 50 TL / çıkış kartı
  - Nasip ve Kamu Fonu kartı çektirme
  - İşlem günlüğü
- Cari durum (bakiyeler, sahiplik, ipotek, ev sayısı, Kodes bayrağı, günlük) tarayıcıda saklanır; oyunun tamamı yeniden oynatılamaz.
- Oyuncu ekleme/çıkarma ikincil ihtiyaç; isim ve fotoğraf düzenlenebilir olmalı.
- Online oda, sunucu, veritabanı, çok oyunculu senkronizasyon yok.

## 2. Kesinleşen Ürün Kararları (2026-11-29)

1. **Konum, sıra, tur ve zar arayüzden kalkacak.** Uygulama zar atmaz, oyuncu taşımaz, sıra takip etmez. Zar yalnızca Kamu Hizmeti kirası için "zar toplamı" olarak elle girilir.
2. **Kira:** Hesapla → tutarı göster → **"Öde" onayı** → ödeyen ve sahip bakiyelerine işle. Otomatik tahsilat yok.
3. **Kart:** Çek → kartı göster → para/Kodes/çıkış kartı gibi sonucu **"Uygula" butonuyla bankacı uygular**. Hareket gerektiren kartlar yalnızca bilgi olarak gösterilir (masada oynanır). Otomatik para hareketi yok.
4. **Geri al:** Son **2 işlem** geri alınabilir (her işlem öncesi oturum anlık görüntüsü).
5. **Kodes:** Yalnızca durum bayrağı ("Kodes'te" / değil). Tur veya deneme sayacı yok. Bankacı masada 3 tur / 3 çift zar kuralını kendi takip eder. Uygulama: Kodes'e gönder, 50 TL ödet, çıkış kartı ver/kullan.
6. **İflas otomatik değil.** Bakiye eksiye düşünce yalnızca uyarı; iflas işaretleme bankacının kararı. Mülkler otomatik devredilmez veya silinmez.
7. **Fotoğraflar her oturuma özeldir.** Her oyuncu için **"Kamerayla çek"** ve **"Galeriden seç"** seçenekleri sunulur; varsayılan olarak her oturumda yeni fotoğraf alınır. Yeni oturumda istenirse önceki fotoğrafları koruma seçeneği de bulunur. Fotoğraflar o oturumun anısıdır ve geçmiş kaydında ayrıca saklanır.
8. **Kart destesi:** Fiziksel Nasip/Kamu Fonu destesi yok (en azından şimdilik). Uygulamanın 16+16 kartlık destesi tek kaynaktır; her çekilişte rastgele kart gelir, deste bitince karıştırılıp yenilenir. Fiziksel desteyle senkronizasyon gerekmez.
9. **JSON dışa/içe aktarma kalacak.** Cari oturum (oyuncular, bakiyeler, sahiplikler, ev/konak, ipotek, Kodes/iflas, işlem günlüğü) `.json` olarak indirilebilir ve geri yüklenebilir. **Fotoğraflar da dosyaya dahildir** (Base64; fotoğraf başına en fazla 300 KB). İçe aktarma önce doğrular ve onay ister.
10. **Geçmiş / Anılar:** Tamamlanan oturumlar ayrı bir bölümde saklanır ve yeni oturum bunları silmez. Her kayıt: tarih/saat, oyuncular (isim + fotoğraf), final bakiyeler, kazanan (varsa), tam işlem günlüğü ve mülk özeti. Kayıtlar uygulamada görüntülenebilir ve JSON olarak dışa aktarılabilir.
11. **Oturum bitişi:** Uygulama oyunun bittiğini kendiliğinden bilemez. Bankacı **"Oturumu Bitir"** der ve **kazananı listeden kendisi seçer** (veya "kazanan yok"). Özet + günlük anılara kaydedilir; kazanan "Kazananlar" listesinde görünür. Ardından yeni oturum başlatılabilir.
12. **Depolama modeli (hibrit):** Tarayıcı, güvenlik nedeniyle cihazdaki bir dosyaya sessizce yazamaz. Bu yüzden:
    - Oyun sırasında çalışma kopyası otomatik olarak IndexedDB'de tutulur.
    - "Oturumu Bitir" anında o oturumun **anı dosyası (JSON) cihaza indirilir**; ayrıca uygulamadaki Geçmiş'te kopyası kalır.
    - Geçmiş kayıtları tek tek veya toplu olarak JSON dosyası şeklinde dışa aktarılabilir/içe aktarılabilir.
    - Tamamen "sadece cihaz dosyası" modeli her açılışta dosya seçmeyi gerektirir ve otomatik kaydı imkânsız kılar; bu yüzden kullanılmaz.
    - (İleride, destekleyen tarayıcılarda File System Access API ile seçilen bir arşiv dosyasına otomatik yazma eklenebilir; iOS Safari'de çalışmaz.)

## 3. Hedef Arayüz Akışı

Sekmeler: **Oyuncular · Emlak · Kartlar · Günlük · Geçmiş**

### Oyuncular
- Fotoğraf + isim + bakiye.
- Fotoğraf kaynağı: **"Kamerayla çek"** veya **"Galeriden seç"**. Her oturumda yeni fotoğraf teşvik edilir; istenirse önceki fotoğraf korunur.
- Hızlı tutarlar: +10, +50, +100, +200, +500, ± serbest tutar + açıklama.
- Oyuncular arası transfer.
- Kodes'e gönder / 50 TL öde / çıkış kartı kullan.
- İflas işaretle / işareti kaldır.
- İsim ve fotoğraf düzenleme.

### Emlak
- 40 kare, renk gruplarına göre; mülk adı, fiyat, sahip, ev/konak, ipotek durumu.
- Mülkü **oyuncuya ata / sahipsiz yap** (satın alma sadece tahtada olduğu için giriş bankacıdan).
- Ev/konak ekle–çıkar (eşit inşa kuralı korunur; bankacı isterse engel uyarısı).
- İpotek / ipoteği kaldır (+%10 işlem ücreti).
- Kamu Fonu'na sat (%75; ipotekli veya evli mülk satılamaz).
- **Kira hesaplayıcı:**
  - Girdiler: mülk, ödeyen, sahip, gerekirse zar toplamı.
  - Arsa: ev/konak tablosu, tam renk setinde iki kat.
  - Uğrak Noktası: sahip olunan nokta sayısına göre.
  - Kamu Hizmeti: zar toplamı × 4 / × 10.
  - Nasip 6–7 için **1.5 kat** (yukarı yuvarlama), Nasip 8 için **10 kat** seçeneği.
  - Sonuç gösterilir; "Öde" ile ödeyen → sahip transferi yapılır.

### Kartlar
- "Nasip Çek" ve "Kamu Fonu Çek" butonları; 16'şar kartlık deste, deste bitince karıştırılıp yenilenir.
- Fiziksel kart destesi kullanılmayacak; kartın kendisi ve metni uygulamadan gelir.
- Kart başlığı ve açıklaması gösterilir.
- Sonuç eylemleri: para ekle/düş, Kodes'e gönder, çıkış kartı ver.
- Hareket/konum gerektiren kartlar yalnızca bilgi metni olarak gösterilir.

### Günlük
- Tüm işlemler açıklama, oyuncu, tutar ve saatle listelenir.
- İşlem günlüğü oturumun parçasıdır; IndexedDB'de saklanır ve JSON dışa aktarmaya dahildir. Ayrı bir dosya değildir.
- Geri alma da günlüğe yazılır ("şu işlem geri alındı").
- Son 2 işlemi geri al butonu.

### Geçmiş / Anılar
- "Oturumu Bitir" ile kapatılan her oturum burada bir anı kartı olarak durur.
- Kart üzerinde: tarih/saat, oyuncu fotoğrafları ve isimleri, kazanan, final bakiyeler; altında açılabilir tam günlük ve mülk özeti.
- Fotoğraflar her kayda **ayrı kopya** olarak gömülür (o günün fotoğrafı sonradan değişmez).
- Yeni oturum başlatmak bu kayıtları silmez.
- Kayıt bazında "JSON olarak dışa aktar" ve (istenirse) silme; üstte "tüm anıları dışa aktar".
- Ayrıca üstte "Kazananlar" listesi: tarih + kazanan + oyuncu sayısı.

### Oturum
- IndexedDB otomatik kayıt (cari durum + fotoğraflar).
- "Yeni Oturum": bakiyeler, mülkler, günlük ve desteler sıfırlanır; **Geçmiş/Anılar korunur**. Her oyuncu için yeni fotoğraf çekmeyi/seçmeyi teşvik eden ekran; "önceki fotoğrafları koru" seçeneği de var.
- "Oturumu Bitir": kazanan bankacı tarafından seçilir (veya "kazanan yok"), özet + günlük anılara kaydedilir ve **anı JSON dosyası cihaza indirilir**; ardından yeni oturum başlatılır.
- JSON dışa/içe aktarma: **kalacak** (fotoğraflar dahil, doğrulama + onay ile).

## 4. Değişmeyen Oyun Kuralları

> **2026-12-06 notu:** Aşağıdaki tutarlar **varsayılan şablon** değerleridir. Kurulumdaki *Tahtayı Özelleştir* ile kare adları, fiyat/kiralar, bağış-vergi tutarları, kart metin/tutarları ve başlangıç/geçiş/Kodes bedelleri değiştirilebilir. **Değişmeyen yapı:** 40 kare dizilimi ve özel kare konumları, renk grubu üyelikleri, kart sayısı (16+16) ve eylem türleri, ipotek %50 / kaldırma +%10 işlem ücreti, 4 ev + 1 konak ve eşit inşa/satış, Kamu Fonu satış oranı (%75; Miras %80), ev/konak satış iadesi %50, açık artırma olmaması ve Ücretsiz Otopark'ta ödeme olmaması.

- 2–6 oyuncu, başlangıç 1500 TL, geçiş +200 TL; tahta 40 kare.
- Başlangıç = 0, Kodes = 10, Kodese Gir = 30, Ücretsiz Otopark = 20.
- Kodes: 50 TL veya çıkış kartı; 3 tur / 3 çift zar bankacı tarafından masada uygulanır.
- İpotek: bedelin %50'si; geri alımda +%10 işlem ücreti.
- Yapı: 4 ev + 1 konak; eşit inşa; tam sette boş arsa kirası iki katı.
- Vergiler: Tellidede 200 TL, Lüks Vergisi 100 TL; Ücretsiz Otopark'ta para yok.
- 16 Nasip + 16 Kamu Fonu; deste bitince kullanılanlar karıştırılıp yeniden konur.
- Açık artırma yok; satın almayan oyuncu mülkü Kamu Fonu'nda bırakır.
- Kamu Fonu'na satış: bedelin %75'i; mülk sahipsiz kalır.
- Nasip 6–7: en yakın Uğrak Noktası, kira 1.5 kat (yukarı yuvarlanır).
- Nasip 8: en yakın Kamu Hizmeti, yeniden zar, toplamın 10 katı.
- Kart metinleri 1 tabanlı, kod 0 tabanlıdır (11. kare = index 10).

## 5. Mevcut Kod ile Hedef Arasındaki Fark

### Şu anki durum (tamamlandı, fakat yeni modele uymuyor)
- `src/TontikMonopoly.Core` + `src/TontikMonopoly.Web` mimarisi kurulu; `dotnet build` 0 hata/0 uyarı.
- Motor şu an **tam oyun simülatörü**: aktif oyuncu, zar, konum, tur, otomatik kira, otomatik kart etkisi, Kodes tur sayacı, otomatik iflas.
- Kurulum/oyun ekranları, IndexedDB kaydı, fotoğraf, günlük, JSON, responsive tasarım çalışıyor.
- Bu kod doğru çalışıyor ancak kesinleşen ürün tanımıyla çelişiyor.

### Hedef sadeleştirme (uygulanıyor)
- [x] `GameEngine` içinden konum, sıra, tur, zar, otomatik iniş/kart/iflas akışı çıkarıldı.
- [x] `GameState` sadeleşti: oyuncular, mülkler, desteler, günlük, oturum bayrağı; konum/tur/zar alanları kaldırıldı.
- [x] Her işlemde oyuncu seçimi; "aktif oyuncu" varsayımı kalktı.
- [x] Emlak: sahiplik atama, inşa, ipotek, Kamu Fonu'na satış ve kira hesaplayıcı motoru hazır.
- [x] Kart: çek → göster → "Uygula" (hareket kartları bilgi olarak).
- [x] Son 2 işlem için geri alma (snapshot yığını).
- [x] Kodes: yalnızca durum + 50 TL/çıkış kartı; tur sayacı yok.
- [x] İflas: yalnızca işaretleme; otomatik mülk devri yok.
- [x] `SessionMemory` + `EndSession(kazanan)` modeli hazır.
- [x] Fotoğraflar JSON dışa/içe aktarmaya dahil; kamera/galeri.
- [x] Yeni oturumda fotoğraf koru/yenile panosu, oyuncu rozeti ve yenileme yolları (7. aşama).
- [x] Geçmiş/Anılar deposu + "Oturumu Bitir" + anı JSON indirme + Geçmiş sekmesi arayüzü (6. aşama).
- [x] Dışa aktarma tek kaynaktan (`ArchiveExporter`), yedek hatırlatıcısı (`BackupTracker`) ve depolama yazma hatası uyarısı (`GameSession.StorageError`).
- [x] Mevcut hesaplama yardımcıları (kira, ipotek, satış, inşa) yeniden kullanıldı.

## 6. Korunacaklar

- `Data/GameData.cs`: tahta, 16+16 kart, tüm sabitler (tek doğruluk kaynağı).
- `Models`: Player, Property, Card, GameLogEntry (sadeleştirilerek).
- Kira/ipotek/inşaat/Kamu Fonu satışı hesaplamaları.
- `GameSerializer` (JSON) ve Web tarafındaki IndexedDB `GameSession` / `PhotoStore`.
- Tasarım sistemi, koyu/açık tema, fotoğraf avatarı, responsive yerleşim.
- Arşiv: `C:\Users\Ömer\Desktop\tontikopoly-yedek-2026-11-29.zip`, `C:\Users\Ömer\Desktop\tontikopoly-eski-2026-11-29\` ve sadeleştirme öncesi `C:\Users\Ömer\Desktop\tontikopoly-yedek-once-sadelestirme-2026-11-29-1432.zip`.

## 7. Doğrulama (mevcut kod için)

- `dotnet build` (`TontikMonopoly.sln`) → 0 uyarı, 0 hata.
- **4–5. aşama motor smoke testi (48 kontrol) → 48/48 geçti** (geçici konsol projesi, repo dışında; sonra silindi): deste döngüsü (16 farklı kart, tükenince yenileme), her kart türünün önizlemesi/uygulaması, iflas işaretli oyuncunun sayılmaması, ev/konak masrafı, yalnızca masada oynanan kartların günlük/geri alma yuvasını tüketmemesi, geri alma (bakiye, günlük korunumu, deste dönüşü, LIFO).
- **Headless Edge arayüz testi (19 kontrol) → 19/19 geçti**: kurulum, 3 oyuncu, oturum başlatma, Kartlar sekmesi (deste sayacı 16/16 → azalan), kart çekme/gösterme/önizleme, "Uygula → İsim", günlük kaydı, geri alma (mesaj + "Geri alındı" satırı + bakiye dönüşü), mobil tek sütun, Blazor hata çubuğu kapalı, konsolda hata yok. Ekran görüntüleriyle görsel denetim yapıldı.
- İlk smoke koşusu gerçek bir hata yakaladı: `DrawCard` geri alma anlık görüntüsünü kart düştükten sonra alıyordu; düzeltildi.
- **Dört ayrı headless Edge koşusu, toplam 76 kontrol → hepsi geçti** (araçlar `%TEMP%\tontik-edge\drive.js`, `drive6.js`, `drive7.js`, `drive8.js`):
  - `drive.js` (Kartlar + Günlük + 2 adımlı geri alma) **19/19** — 6. aşama refactorlarından sonra regresyon kontrolü olarak tekrar koşturuldu.
  - `drive6.js` (Geçmiş uçtan uca) **31/31**.
  - `drive7.js` (IndexedDB kalıcılığı) **9/9** — sayfa yenilenince bakiye geri geliyor, deste durumu (15/16) korunuyor, günlük korunuyor, oturum doğrudan oyun ekranında açılıyor, uygulanmamış kart bilinçli olarak boş.
  - `drive8.js` (fotoğraf akışı + depolama uyarısı) **24/24** — kurulumda gerçek PNG seçme (CDP `DOM.setFileInputFiles`), **1 MB fotoğrafın kabul edilip 512×512 JPEG'e (157 KB) küçültülmesi**, **11,5 MB dosyanın reddedilmesi** ("Fotoğraf 10 MB'tan küçük olmalı.") ve reddedilen dosyanın önceki fotoğrafı bozmaması, oturum şeridinde fotoğraflar, anı JSON'undaki gömülü kopyanın depodaki küçültülmüş JPEG ile birebir aynı olması, yeni oturumda fotoğrafların korunması, fotoğrafı silip baş harfe dönme, **silinen fotoğrafa rağmen anı kartının o günün gömülü kopyasını göstermesi**, yenilemeden sonra ikisinin de doğru durumda kalması; **yazma engellendiğinde uyarının çıkması, işlemin yine de yapılması, "Tamam" ile kapanması ve yazma düzelince kendiliğinden kalkması**.
  - `drive10.js` (yedek hatırlatıcısı) **14/14** — boş uygulamada çıkmıyor; oturum başlayınca çıkıyor; yalnızca ilgili buton görünüyor; "Sonra" kapatıyor ve erteleme **sayfa yenilemesinden sonra da sürüyor**; eski yedek tarihi yazılınca "Son yedek: 01.01.2020" ile tekrar çıkıyor; buton oturum dosyasını gerçekten indiriyor (`tontikopoly-oturum-*.json`); yedek alınınca kalkıyor ve yenilemeden sonra dönmüyor; anı varken "Anıları Dışa Aktar" çıkıyor ve `tontikopoly-gecmis-*.json` indiriyor.
  - Küçültme/uyarı değişikliklerinden sonra dört eski koşu tekrar koşturuldu: **19/19, 31/31, 9/9, 24/24** (regresyon yok). Banner yerleşimi düzeltildikten sonra `drive10` ve `drive8` tekrar: 14/14, 24/24.
  - `drive10.js` yerini `drive11.js`'e bıraktı (kalıcılık izni + olay tabanlı hatırlatma, **18/18**): şerit koşulları, sessiz açılış denemesi, izin reddi/gerekçesi, izin verilince ve **yenilemeden sonra** şeridin kalkması, kapatma/yedek durumunun yenilemeye dayanması, içerik değişince şeridin dönmesi, anı dosyasının gerçekten inmesi.
  - `drive12.js` (yeni oturumda fotoğraf koru/yenile, **31/31**): ilk kurulumda pano yok; oturum bitmeden pano/rozet yok; "Oturumu Bitir" ve "Yeni Oturum" sonrası pano + "önceki oturum" rozeti + `photos-carried` IndexedDB kaydı; "Olduğu gibi kalsın" (fotoğraf kalır, işaret silinir, yenilemeye dayanır); "Hepsini temizle" (fotoğraf depodan düşer, baş harfe döner, yenilemeye dayanır); yeni fotoğrafın panoyu çıkarmaması; sonraki oturumda yalnızca fotoğraflı oyuncunun işaretlenmesi; mobilde yatay taşma yok, konsolda hata yok.
  - **Test taklidi düzeltmesi:** `drive11` ilk koşuda 1 hata verdi ("kalıcı izin yenilemeden sonra da şeridi çıkarmıyor"). Sebep uygulama değil, testin `navigator.storage` taklidiydi: kalıcılık bayrağı normal JS değişkeninde tutuluyordu ve `addScriptToEvaluateOnNewDocument` her yenilemede sıfırlıyordu. Gerçekte `persisted()` izni origin'e bağlıdır ve yenilemeye dayanır; taklit `localStorage`'a taşındı, 18/18 geçti.
- **6. aşama headless Edge uçtan uca testi (31 kontrol) → 31/31 geçti**: 3 oyuncu → +200/+50 → mülk devri → "Oturumu Bitir" + kazanan seçimi → anı JSON'unun inmesi (içerik denetimi: kazanan, 40 kare, 3 oyuncu, günlük, photos alanı, sahiplik) → kurulum ekranı duyurusu → yeni oturum (anı silinmiyor, rozet 1) → anı kartı (kazanan, final bakiyeler, rozetler, kazanan vurgusu) → detay (mülk özeti + tam günlük) → kayıt ve toplu dışa aktarma → silme → geri içe aktarma → cari oturum yedeğinin reddi → mobilde yatay taşma yok → konsolda hata yok. Ekran görüntüleriyle görsel denetim yapıldı.
  - Bu koşunun ilk turunda 5 başarısız çıktı: ikisi gerçek hata (yukarıda "Bulunan ve düzeltilen hatalar"), üçü test tarafında içermelerdi (`innerText` CSS `text-transform:uppercase`'ü yansıtıyor; JSON'da `"ownerId": 1` boşluklu yazılıyor; boş durum metni yanlış panelden okunmuş).
- Eski simülatör dönemine ait testler (zar/hareket/satın alma) artık geçersizdir; yerini yukarıdaki yeni akış testleri aldı.
- Testler repo dışındaki geçici araçlarla çalıştırıldı (`%TEMP%\tontik-edge\drive.js`, `drive6.js`); depoya kalıcı test hâlâ eklenmedi.

## 8. Sıradaki Görevler (özgün 7 aşamalı plan)

1. [x] Model ve engine sadeleştirme.
2. [x] Sekmeli arayüz (Oyuncular · Emlak · Kartlar · Günlük · Geçmiş kabuğu; Oyuncular işlevsel).
3. [x] Sahiplik atama + kira hesaplayıcı (Emlak sekmesi işlevsel).
4. [x] Kart çekme + "Uygula" (Kartlar sekmesi işlevsel).
5. [x] 2 adımlı geri alma (Günlük sekmesi işlevsel).
6. [x] Geçmiş/Anılar + Oturumu Bitir + kazanan (Geçmiş sekmesi işlevsel).
7. [~] Fotoğraf + JSON:
   - [x] Kamera/galeri ile fotoğraf (kurulum + Oyuncular sekmesi), cihazda saklama — gerçek dosyayla uçtan uca doğrulandı. Seçilen dosya 10 MB'a kadar; tarayıcıda 512 px JPEG'e küçültülüp saklanıyor (eski 300 KB kabul sınırı gerçek telefon fotoğraflarını engelliyordu).
   - [x] JSON dışa/içe aktarma; fotoğraflar Base64 olarak `TontikArchive` içinde.
   - [x] Geçmiş kaydında fotoğrafın **ayrı kopya** olarak saklanması (6. aşamada bağlandı: anı kartı `SessionMemory.Photos` içindeki gömülü kopyayı gösterir, `PhotoStore`'a dokunmaz).
   - [x] Yeni oturumda "önceki fotoğrafları koru / yenile" akışının belirgin arayüzü (2026-11-30; ayrıntı "7. aşama tamamlananlar").

**Tamamlayıcı teknik işler (aşama dışı):** kural hesaplamaları için **depoya kalıcı** otomatik testler (4–5. aşamada kullanılan 48 kontrol repo dışındaki geçici projede çalıştırıldı, depo testi olarak eklenmedi); test koşulabilirliğini artırmak için istenirse `git init` + commit.

### 2–3. aşama tamamlananlar (2026-11-29)
- `GameScreen`: başlık eylemleri (dışa/içe aktar, yeni oturum, oturumu bitir + kazanan seçimi), oyuncu şeridi, sekmeli gövde, anı kaydetme + anı JSON indirme + yeni oturum kurulumuna dönüş.
- `PlayersTab`: isim düzenleme, kamera/galeri fotoğrafı, hızlı tutarlar, serbest ± tutar + açıklama, oyuncular arası transfer, Kodes gönder/50 TL öde/çıkar, çıkış kartı ver–kullan, iflas işaretle–kaldır.
- `EmlakTab`: renk grupları + Uğrak Noktaları + Kamu Hizmetleri + Özel Kareler olarak 40 kare; mülk detay modalı; sahiplik atama, yapı, ipotek, Kamu Fonu'na satış; kira hesaplayıcı (normal, Nasip 1.5×, Nasip 10×) ve "Öde".
- `PhotoStore`: 300 KB sınırı, `SetFromFileAsync`, `Snapshot`, `ReplaceAsync`.
- `GameSession`: `state-v3` anahtarı, `ConfirmAsync`, `DownloadAsync`.
- `HistoryStore`: `history-v1`, ekle/sil/birleştir.
- JSON içe aktarma: `TontikArchive`, ham `GameState` ve `SessionMemory` dosyalarını tanır; onay ister.
- **Durma noktası:** 2. ve 3. aşama bitti. Sıradaki: 4 (Kartlar), 5 (Geri alma), 6 (Geçmiş/Anılar), 7 (Fotoğraf + JSON — kısmen yapıldı).

### 4–5. aşama tamamlananlar (2026-11-30)

**Kartlar (4. aşama)**
- `KartlarTab`: iki deste kartı (Nasip sarı / Kamu Fonu camgöbeği) ile kalan kart sayacı (`n/16`) ve "Nasip Çek" / "Kamu Fonu Çek" butonları.
- Çekilen kart modal değil **sayfa içi panel** olarak gösterilir: başlık, açıklama, masada-hareket notu, uygulanacak oyuncu seçimi, sonuç önizlemesi ve **"Uygula → OyuncuAdı"** butonu.
- Çekilen kart `GameSession.PendingCard` içinde tutulur; sekmeler arasında gezinince kaybolmaz (Nasip 6–8 akışında Emlak'taki kira hesaplayıcıya bakmak için gerekli). IndexedDB/JSON'a yazılmaz, oturum sıfırlanınca temizlenir.
- `GameEngine.PreviewCard(card, playerId)` → yeni `CardPreview` kaydı: `Effect` (Money/Kodes/ExitCard/TableOnly), oyuncuya net `Amount`, tek cümlelik `Explanation`, `RequiresTableMove`, `RentModifierHint`. Para tutarı ev/konak ve oyuncu sayısına bağlı olduğundan tek kaynak burasıdır; `ApplyCard` günlük satırını da buradan üretir (mesaj tekrarı yok).
- Yalnızca masada oynanan kartlar (GoToProperty, GoBack3Spaces, en yakın Uğrak/Kamu Hizmeti) için "Uygula" yoktur; bakiyeyi değiştirmez, günlük ve **geri alma yuvası tüketmez** (`ApplyCard` bu kartlarda hiçbir yan etki üretmez).
- Yeni `CardEffect` enum'u ve `CardPreview` modeli eklendi.

**Günlük + geri alma (5. aşama)**
- `GunlukTab`: "Geri Alma" paneli (son 2 işlem, en yenisi üstte; LIFO nedeniyle sıradaki pasif) + tam işlem günlüğü (en yeni üstte, tür etiketi, saat, tutar renkli).
- `GameEngine.MaxUndoSteps` public; `UndoDescriptions` artık **en yeniden eskiye** sıralı.
- **Geri alma günlüğü silmez:** anlık görüntüden yalnızca oyun durumu (oyuncular, mülkler, desteler) geri yüklenir; canlı günlük korunur ve altına "Geri alındı: …" satırı eklenir. Bankacının denetim izi eksiksiz kalır.

**Bulunan ve düzeltilen hatalar**
- **Deste hiç yenilenmiyordu:** `DrawCard` çekilen kartı destenin altına koyuyordu; deste hiç tükenmiyor, her 16 çekilişte aynı sıra tekrarlıyordu. Artık kart desteden düşer; deste boşalınca tüm 16 kart karıştırılıp yeniden konur (4. bölüm kuralı: "Deste bitince kullanılan kartlar karıştırılıp yeniden konur"). Eski `state-v3` kayıtları 16 kartla geldiği için uyumlu.
- **Çekiliş geri alınınca deste dönmüyordu:** anlık görüntü kart düştükten sonra alınıyordu; sıralama düzeltildi.

**Web tarafı ortak parçalar**
- `RentTypeLabels`: kira türü etiketleri tek kaynak; `EmlakTab` seçenekleri ve kart ekranındaki yönlendirme aynı metni kullanır.

### 4–5. aşama ürün kararları (onaya açık)
- **"Başlangıç Noktasına İlerle" kartı:** piyon hareketi masada, ancak kartın **+200 TL sonucu uygulamada** işlenir (`Effect = Money`, `RequiresTableMove = true`). Gerekçe: sonuç koşulsuz ve uygulama geçiş parasını hiç takip etmediği için çift sayma riski yok. İstenirse `TableOnly` yapılabilir.
- **Yalnızca masada oynanan kartlarda "Uygula" butonu yoktur**; yalnızca "Kapat" vardır. Çekim zaten günlüğe yazıldığı için ek kayıt gerekmez.
- **Nasip 6–8 için kira yönlendirmesi:** kart paneli, Emlak sekmesindeki kira hesaplayıcıda hangi türün seçileceğini yazar (sekme otomatik geçilmez; ayrıca çekilen kart kaybolmaz).

### 6. aşama tamamlananlar (2026-11-30)

**Geçmiş sekmesi (`GecmisTab`)**
- **Kazananlar** paneli: kazanan adı + final bakiyesi + oyuncu sayısı + tarih; kazananı olmayan oturumlar listelenmez.
- **Anı kartları:** tarih · süre · "Kazanan: X" başlığı; rozetler (oyuncu sayısı, işlem sayısı, `sahipli/28` mülk); oyuncu hapları (gömülü fotoğraf veya baş harf, final bakiyesi, Kodes/İflas rozetleri, kazananın hapı amber vurgulu).
- **Detayı Aç** ile: **mülk özeti** (oyuncu bazında mülk adları + "2 ev / konak / ipotekli" ekleri + sahipsiz kare sayısı) ve **tam günlük**.
- Kayıt bazında **JSON olarak Dışa Aktar** (adı "Oturumu Bitir"de inen dosyayla aynı: `tontikopoly-ani-yyyyMMdd-HHmm.json`), **Sil** (onaylı; "cihaza indirdiğin JSON yedeği silinmez" notuyla), üstte **Tüm Anıları Dışa Aktar** ve **Geçmiş İçe Aktar**.
- **İçe aktarma üç biçimi de kabul eder:** `TontikHistoryArchive`, `SessionMemory` listesi, tek `SessionMemory`. Kayıt sayısı kadar onay ister, tahta yapısı uyuşmayan kayıtları atlar ve sayısını söyler; `HistoryStore.MergeAsync` Id ile mükerrerini ekler.

**Ortak parçalar**
- `LogList.razor`: günlük satırı görünümü tek yerden (Günlük + anı detayı). Sıralamayı çağıran taraf belirler; `GunlukTab`deki tekrar eden etiket tabloları buraya taşındı.
- `TontikHistoryArchive` modeli: `Type = "TontikopolyGecmisi"` + `Memories` listesi.
- `Session.Announcement`: oturum bitince ekran kurulum ekranına döndüğü için GameScreen mesajı hiç basılamıyordu; tek seferlik duyuru artık kurulum ekranında görünüyor ve yeni oturum başlayınca temizleniyor.

**Bulunan ve düzeltilen hatalar**
- **Duyuru hiç görünmüyordu:** `Announcement`, `Engine.PrepareNewSession()` çağrıldıktan *sonra* set ediliyordu; o çağrı ekranı kurulum ekranına çevirip render'ı tetikliyor, yani banner basılmadan önce gelmiyordu. Sıra düzeltildi (duyuru önce yazılır).
- **"Cari oturum yedeği" Geçmiş'e anı olarak sızıyordu:** `SessionMemory.EndedAt` varsayılanı `DateTime.Now` olduğu için, `endedAt` alanı olmayan bir JSON (ör. `TontikArchive`) `SessionMemory` olarak çözümlendiğinde "bitiş tarihi var" gibi görünüp doğrulamayı geçiyordu. Varsayılan kaldırıldı (bilerek boş); içe aktarmada "anı" ile "cari oturum yedeği" artık ayrışıyor. Gerçek anıyı yalnızca `GameEngine.EndSession` üretir ve tarihi o zaman yazar.

### 6. aşama ürün kararları (onaya açık)
- **Kazananlar listesi yalnızca kazanan seçilmiş oturumları gösterir**; "kazanan yok" ile kapatılanlar anı kartı olarak kalır ama listeye girmez.
- **Geçmiş içe aktarma ile oturum içe aktarma ayrı kapılardır:** Geçmiş'teki "Geçmiş İçe Aktar" yalnızca anı ekler, cari oturuma dokunmaz. Cari oturum yedeği üstteki "İçe Aktar"dan yüklenir; Geçmiş'e böyle bir dosya seçilirse anlaşılır bir hata mesajı verilir.
- **Anı kartı, fotoğrafı `PhotoStore`'dan değil kaydın kendi `Photos` alanından okur** (`PlayerAvatar` `UseStore=false` + `PhotoUrl` ile) — o günün fotoğrafı sonradan değişirse anı bozulmaz.
- **Geçmiş'e oturum kurulumundan erişilemez:** anı kartlarını görmek için önce yeni oturum başlatılmalı. Bunu yumuşatmak için kurulum ekranında duyuru satırı var; kalıcı çözüm (kurulum ekranından Geçmiş'i açmak) istenirse ayrıca kararlaştırılacak.

### 7. aşama tamamlananlar (2026-11-30)

**Yeni oturumda "önceki fotoğrafları koru / yenile" akışı**
- **İşaret:** Oturum `Oturumu Bitir` veya onaylı `Yeni Oturum` ile kapandığında `PhotoStore.MarkCarriedOverAsync()` eldeki tüm fotoğrafları "önceki oturumdan" diye işaretler ve `photos-carried` anahtarıyla IndexedDB'ye yazar; sayfa yenilense de sürer. Hiçbir fotoğraf silinmez.
- **Pano (`SetupScreen`):** Kurulum ekranında işaretli oyuncu varsa "Fotoğraflar önceki oturumdan" paneli çıkar: korunan oyuncu sayısı, "Olduğu gibi kalsın" (işaretleri siler, fotoğraflar kalır) ve "Hepsini temizle" (yalnızca işaretli fotoğrafları siler, onay ister, avatarlar baş harfe döner).
- **Oyuncu satırı:** İşaretli her oyuncuda "önceki oturum" rozeti; yanında zaten var olan **Kamerayla çek** / **Galeriden seç** / **Fotoğrafı sil** düğmeleri. Yeni fotoğraf seçmek o oyuncunun işaretini kendiliğinden kaldırır (yeni kare geldi).
- **Karar noktaları:** İşaretler `GameSession` durumuna değil `PhotoStore`'a aittir (fotoğraf oyun durumu değil; oyun JSON'una/anıya yazılmaz). Oturum içe aktarma (`Photos.ReplaceAsync`) ve "Tüm fotoğrafları temizle" işaretleri temizler. Yeni oyuncu ekleme/çıkarma mevcut kimliklerle çalıştığı için fotoğraflar oyuncuya bağlı kalır.
- **Doğrulama:** `drive12.js` **31/31**; gerçek dosyayla (PNG) kurulum → oturum → bitir → koru/temizle → yenileme → yeni oturum zinciri uçtan uca. Ekran görüntüleri `%TEMP%\tontik-edge\10-foto-carry.png`, `11-foto-carry-mobil.png`.

### Fotoğraf onarımı (2026-11-30)

- **Hata:** Fotoğraf seçildiğinde dosya okunup IndexedDB'ye yazılıyor, **ancak ekranda hiçbir şey değişmiyordu.** `PlayerAvatar` fotoğrafu depodan okuyor; parametreleri (`PlayerId`, `Name`, `Accent`, …) değişmediği için Blazor bileşeni yeniden çizmiyor, depo okunmuyordu. Yeni sekime/sayfaya geçene kadar kullanıcı fotoğrafın geldiğini göremiyordu — veri doğru, görsel geri bildirim yok.
- **Onarım:** `PhotoStore` bir `Changed` olayı yayınlıyor (`SetAsync / RemoveAsync / ReplaceAsync / ClearAsync` sonrasında); `PlayerAvatar` `IDisposable` olarak bu olaya abone olup `StateHasChanged` tetikliyor, `Dispose`'ta aboneliği bırakıyor. Böylece şeritteki, Oyuncular sekmesindeki ve kurulum ekranındaki tüm avatarlar aynı anda yenileniyor.
- Fotoğraf durumu oyun durumu olmadığı için `GameSession.Changed` **bilinçli kullanılmadı**: o olay her çağrıda tam durum JSON'unu IndexedDB'ye yazdırıyor (fotoğraf için gereksiz) ve yanlış anlam taşırdı.
- Anı kartları `UseStore=false` + açık `PhotoUrl` kullandığı için bu olaydan etkilenmez; "o günün fotoğrafı sonradan değişmez" kuralı bozulmadı (test edildi).

### Fotoğraf küçültme + depolama uyarısı (2026-11-30)

**1. Fotoğraf avatar boyutuna küçültülüyor (`tontik.shrinkImage` + `PhotoStore`)**
- Ölçüler: en uzun kenar **512 px**, **JPEG kalitesi 0,82**, saydamlık için beyaz zemin, EXIF yönü `imageOrientation: "from-image"` ile düzeltilir.
- Kabul sınırı **seçilen dosya** için 10 MB, **saklanan veri** için 300 KB güvenlik sınırı. Eskiden 300 KB doğrudan kabul sınırıydı; yani **telefonla çekilen gerçek bir fotoğraf (2–5 MB) hiç kabul edilmiyordu** — asıl sorun depolamadan önce buydu.
- Küçültme `canvas` ile tarayıcıda yapılır; yeni paket yok, fotoğraf cihazdan çıkmaz. Sunucu/katman değişikliği yok: mevcut `window.tontik` köprüsüne bir fonksiyon eklendi.
- Küçültmenin çalışmadığı tarayıcıda yedek yol: dosya zaten ≤300 KB ise olduğu gibi saklanır, değilse anlaşılır hata verilir.
- Seçim alanları `data-tontik-photo` ile etiketlenir; anahtarı tek yerden (`PhotoStore.InputKey`) üretir, arayüz ve küçültme çağrısı aynı değeri kullanır.
- Ölçülen: 1 MB PNG → 512×512 JPEG **157 KB** (test görüntüsü amaçsız gürültü; gerçek fotoğrafta ~30–60 KB beklenir).

**2. Depolama hatası artık görünür (`GameSession.StorageError`)**
- `GameSession` (durum), `PhotoStore` (fotoğraflar) ve `HistoryStore` (anılar) yazma başarısız olduğunda `ReportStorageFailure("...")` çağırır; `Home` her iki ekranın üstünde tek bir uyarı şeridi basar ("bu cihaza kaydedilemedi … sayfayı yenilersen kaybolur … Dışa Aktar ile yedek al").
- Uyarı işlemi **durdurmaz** (işlem bellekte geçerli kalır), "Tamam" ile kapatılır ve bir sonraki başarılı yazmada kendiliğinden kalkar. Eskiden üç katmanda da hata sessizce yutuluyordu.

**Test tarafından ders:** `window.tontik.set` yamalanarak kota hatası taklit edilmeye çalışıldı; Blazor çözümlenen JS fonksiyon yolunu önbelleğe aldığı için yama uygulamaya ulaşmadı ve "yazma hiç yapılmıyor" gibi yanlış bir sonuç üretti. Doğru yöntem **`IDBObjectStore.prototype.put`** seviyesinde ölçmek/yamalamak: yazmanın gerçekten IndexedDB'ye ulaştığı (`["state-v3"]`) ve yazma reddedildiğinde uyarının çıktığı böyle doğrulandı.

### Depolama kota araştırması (kullanıcı sorusu, 2026-11-30)

Tarayıcı gerçeklerinde **sınırsız istemci depolama yok**; kota tarayıcının ve bugünkü ölçüler cömert (MDN kota/tahliye tablosu + caniuse, bugün doğrulandı):

- **Chrome/Chromium (Edge dahil):** tarayıcı başına toplam disk boş alanının **%60'ına** kadar. Kalıcı modda da aynı.
- **Firefox:** disk boş alanının %10'u ya da 10 GB (küçük olan).
- **Safari (macOS 14+ / iOS 17+):** tarayıcı uygulamaları için disk boş alanının ~%60'ı; eski Safari 1 GB sonra kullanıcıya soruyor.
- **Asıl risk kota değil, Safari'nin tahliye politikası:** bir origin **7 gün boyunca hiçbir kullanıcı etkileşimi görmezse** (tıklama/dokunma) betiklerin yazdığı veriler **siliyor** (sunucu cookie'leri hariç). Yani oyuna bir hafta dokunulmazsa iOS/Safari'de oturum + fotoğraflar + anılar kaybolabilir. Düşük depolama alanındaysa LRU ile de silinebilir; `navigator.storage.persist()` bunu ve LRU tahliyesini engelliyor ama **kotayı büyütmüyor** (MDN: "sınırsız yapmaz").
- **"Dosyalardan seçme" (File System Access API):** `showOpenFilePicker/showSaveFilePicker` — masaüstü Chrome 86+ ✓, Edge 86+ ✓, **Android Chrome 158+ ✓**, **iOS Safari ✗ (hiçbir sürüm)**. Yani birincil depo olamaz (iOS hedef), ama "arşivi seçtiğim dosyaya yaz" ek modu olarak eklenebilir. Zaten tüm tarayıcılarda çalışan manuel yol kullanımda: JSON dışa/içe aktarma.
- Mevcut tasarımın gerçek maliyeti: `photos` ve `history-v1` **tek JSON string** olarak her değişimde baştan yazılıyor. Fotoğraflar ham 300 KB limitiyle ve her anıya kopyalanarak saklanırsa 6 oyuncuda ~2,4 MB/anı (Base64 ile) → 20 anı ~48 MB; kota değil ama her yazımda o string'i serialize etmek telefonda yavaşlar.
- **Öneriler ve durum:** (1) fotoğrafı `canvas` ile küçült → **yapıldı**; (2) yazma hatasını göster → **yapıldı**; (3) `navigator.storage.persist()` + yedek hatırlatması (Safari 7 gün riski) → **beklemede, kullanıcı "dosyaya kayıt" yönünü sordu**; (4) aynı fotoğrafı anılar arasında tek kopyada tut (hash) → beklemede; (5) masaüstünde File System Access API ile seçili dosyaya otomatik yazma → iOS'ta olmadığı için ancak opsiyon.
- **Kullanıcıya cevap (özet):** tarayıcıda sınırsız depo yok; "dosyadan seçme" (FSA) masaüstü Chrome/Edge ve Android Chrome 158+'ta var, **iOS Safari'de yok**, o yüzden birincil depo olamaz. Anı dosyası zaten indirildiği için iOS'ta Dosyalar uygulamasına düşer ve Safari'nin IndexedDB temizlemesinden etkilenmez — risk altında olan **cari oturum** ve **canlı fotoğraflar**.

### Kalıcılık izni + olay tabanlı hatırlatma (2026-11-30)

Kullanıcı isteği: "verim hiç silinmesin; 14 gün / 3 gün sayıları niye var?" → **Zamanlayıcılar kaldırıldı.** O sayılar veri ömrüyle ilgili değildi, yalnızca şeridin ne sıklıkta görüneceğini seçiyordu; artık hiç sayı yok.

- **Asıl çözüm kalıcılık izni.** MDN'in kota/tahliye sayfasındaki kesin kural: tarayıcının otomatik silme mekanizmaları (düşük yer tahliyesi ve Safari'nin "7 gün etkileşim olmazsa sil" kuralı) **`navigator.storage.persist()` ile kalıcılık izni verilmiş origin'lere uygulanmaz.** Şeridin ana butonu bu yüzden **"Kalıcı Yap"**: dokunuşla `persist()` ister (bazı tarayıcılar etkileşim olmadan vermez), izin çıkarsa şerit bir daha görünmemek üzere kalkar. Çıkmazsa gerekçesi ve önerisi söylenir (gizli sekme / site kısıtı) ve yedek butonları önerilmeye devam eder.
- **Açılışta sessiz bir deneme** yapılır (`tontik.persistStorage`), mevcut durum `tontik.storageStatus` ile okunur (`navigator.storage.persisted()`); izin zaten verilmişse şerit hiç görünmez.
- **Şeridin koşulu (sayı yok):** içerik var (başlamış oturum ya da anı) **ve** kalıcılık izni yok **ve** kullanıcı bu içerik durumu için henüz bir şey yapmadı. "Bir şey yapmak" = kalıcı yapmak / yedek almak / kapatmak; hepsi `HandledStamp`e yazılır ve **IndexedDB'de kalıcıdır** (yenilemeye dayanır).
- **Şerit ne zaman geri gelir:** içerik durumu değişince. `ContentStamp = anı sayısı × 1000 + (oturum açıksa 1)` — oyun içi her işlem şeridi geri getirmez; yalnızca yeni oturum başlarken ya da bir oturum anı olarak kapanırken gelir.
- **Her indirilen JSON yedek sayılır:** bütün dışa aktarmalar `GameSession.DownloadAsync`'ten geçtiği için "Oturumu Bitir"in indirdiği anı dosyası da `MarkExportedAsync` tetikler; "Son yedek: …" şeritte gösterilir.
- **`ArchiveExporter`**: dosya adları/biçim tek yerde (`tontikopoly-oturum-*.json`, `tontikopoly-gecmis-*.json`); `GameScreen.ExportAsync` ve `GecmisTab.ExportAllAsync` buraya bağlandı (kopya kod gitti).
- **iOS notu:** hangi tarayıcı açılırsa açılsın (Brave dâhil, hepsi WebKit) File System Access API yok; otomatik "seçili dosyaya yaz" iOS'ta mümkün değil → FSA seçeneği ertelendi. Ayrıca **gizli sekmede veriyi hiçbir şey kurtarmaz** (sekme kapanınca silinir); orada tek güvence indirilen JSON.
- **Kalıcılık izni de kesin garanti değil:** kullanıcı site verisini elle temizlerse, cihaz sıfırlanırsa ya da gizli sekmedeysek veri gider. "Kesin kaybolmasın"ın tek kesin yolu verinin tarayıcı dışında da durması: indirilen JSON — ya da proje kuralları değişirse sunucu.

## 9. Karara Bağlananlar

- [x] Kazananı **bankacı** listeden seçer (veya "kazanan yok").
- [x] JSON dışa/içe aktarma korunacak; **fotoğraflar da dahil** (Base64, fotoğraf başına 300 KB sınırı).
- [x] Fotoğraflar her oturuma özel: **Kamerayla çek** + **Galeriden seç**; yeni oturumda yeni fotoğraf teşvik edilir, "önceki fotoğrafları koru" seçeneği de var.
- [x] Kart destesi: fiziksel deste yok; uygulama destesi tek kaynak, rastgele çekim + 16'da yenileme.
- [x] İşlem günlüğü korunacak; oturumun parçası ve JSON dışa aktarmaya dahil.
- [x] Geçmiş/Anılar: biten oturumlar saklanacak; yeni oturum silmeyecek; kazanan "Kazananlar" listesinde tutulacak.
- [x] Anılarda fotoğraflar kayıt başına **ayrı kopya** (o günün fotoğrafı sonradan değişmez).
- [x] Depolama hibrit: IndexedDB çalışma kopyası + oturum sonunda cihaza **anı JSON dosyası** indirme; Geçmiş'te kopya kalır.
- [x] Masaüstü webcam (canlı kamera) **eklenmeyecek**; fotoğraf kaynağı mobilde kamera, masaüstünde dosya seçici (2026-11-30).
- [x] Anılarda fotoğraf **her kayda ayrı kopya** olarak gömülür (hash/tek kopya yok) (2026-11-30).
- [x] Kalıcılık izni verilmişken ayrı bir "Depolama: kalıcı ✓" bilgisi gösterilmeyecek (2026-11-30).
- [x] **Tam set kirası ipotekli üye varken de iki kattır** (resmî kural, 2026-12-01). İpotekli mülkün kendisi kira getirmez; inşa hakkı ipoteksizlik şartına bağlı kalır.
- [x] **Kodes çıkış kartı adet olarak tutulur** (2026-12-01): oyunda toplam 2 kart vardır, fazlası dağıtılmaz; kart yalnızca Kodes'teyken kullanılır.
- [x] **Kart uygulaması geri alınınca çekilen kart panele döner**; açık kart varken yeni kart çekilemez (2026-12-01).
- [x] **Tahta şablonları herkesçe özelleştirilebilir** (2026-12-06): kare adları/renk etiketleri/fiyat/kiralar, bağış-vergi tutarları, 16+16 kart metni/tutarı, tahta adı ve başlangıç/geçiş/Kodes tutarları değişir; kare dizilimi, renk grubu üyelikleri ve kart eylem türleri `GameData`'dan korunur.
- [x] **Şablon yalıtımı:** Oturum sürerken şablon kilitlidir; her `GameState`/anı kendi tahta kopyasını taşır, cihaz şablonu `template-v1`'de sonraki oturumlar için saklanır. Şablon JSON'u tek başına paylaşılabilir; oturum yedeğinden de tahta çıkarılabilir. README'de tahta "Kütahya temalı" değil **"özelleştirilmiş / customized"** diye anılır.

## 10. Açık Sorular

- [x] Masaüstünde gerçek kamera (webcam) erişimi gerekli mi, yoksa dosya seçici yeterli mi? → **Karar (2026-11-30): mevcut hâl yeterli.** Masaüstünde canlı webcam eklenmeyecek; mobilde `capture` ile kamera, masaüstünde dosya seçici açılır. Gerekçe: fotoğraf opsiyonel avatardır ve oyun fiziksel masada oynanır; `getUserMedia` HTTPS/localhost şartı, izin istemi ve hata akışları getirir — kazanç maliyetin altında. Masaüstünde iki düğmenin de dosya seçici açması bilinçli kabul edildi; etiket değişikliği istenirse ayrı iş.
- [x] Fotoğraf yüklerken **avatar boyutuna küçültülüp JPEG kodlansın mı?** → **Yapıldı (2026-11-30):** 512 px, JPEG 0,82; kabul 10 MB, saklanan 300 KB güvenlik sınırında.
- [x] Anılarda aynı fotoğrafın **tek kopyası** mı tutsun (hash ile), yoksa her anıya ayrı kopya mı? → **Karar (2026-11-30): her anıya ayrı kopya kalacak.** "O günün fotoğrafı sonradan değişmez" güvencesi korunur; depolama maliyeti bilinçli kabul edildi.
- [x] **Safari 7 gün riski:** → **Yedek hatırlatıcısı + `persist()` uygulandı (seçenek a).** Ana ekrana ekleme (PWA: `manifest.json` + `sw.js` tam önbellek + 192/512 ikonlar, `standalone`) kullanıcının 2026-12-08 listesiyle eklendi (en üst bölüm).
- [ ] Şeridin metni/buton etiketleri uygun mu? ("Kalıcı Yap" / "Oturumu Dışa Aktar" / "Anıları Dışa Aktar" / "Kapat".) Zamanlayıcı yok; şerit yalnızca kalıcılık izni yokken ve içerik değiştiğinde çıkar.
- [x] Kalıcılık izni verilmişken şerit hiç görünmüyor; izin durumunu gösteren küçük bir bilgi (ör. ayar satırı "Depolama: kalıcı ✓") istenir mi? → **Karar (2026-11-30): gerek yok.** Ayrı bir bilgi satırı eklenmeyecek.
- [x] Depolama yazması başarısız olduğunda hata **kullanıcıya gösterilsin mi**? → **Gösteriliyor (2026-11-30):** `GameSession.StorageError` + `Home` üstünde tek uyarı şeridi; işlem akışını kesmiyor, "Tamam" ile kapanıyor, yazma düzelince kendiliğinden kalkıyor.
- [ ] Uyarı metni ve yeri beğenilir mi? (Şu an iki ekranın da üstünde kırmızı şerit; alternatif: başlıktaki "Dışa Aktar" yanında nokta/rozet.) **Kullanıcı yerinde görmek istiyor (2026-11-30); karar bekliyor.**
- [x] Anı dosyaları oturum başına ayrı mı indirilsin, yoksa tüm arşiv tek dosya mı olsun? → **İkisi de var (6. aşamada uygulandı):** "Oturumu Bitir"de o oturumun anı dosyası indirilir + kayıt bazında "JSON olarak Dışa Aktar" + üstte "Tüm Anıları Dışa Aktar" (`TontikHistoryArchive`).
- [x] Geçmiş kayıtları sınırsız mı tutulsun, yoksa son 10/20 oturumla mı sınırlansın? → **Sınırsız (6. aşamada uygulandı).** Bilinen risk: fotoğraflar her anıya gömülü olduğu için `history-v1` tek JSON string'i hızla büyür (6 oyuncu × 300 KB ≈ 1,8 MB/oturum, Base64 ile ~2,4 MB); kota dolarsa `HistoryStore.SaveAsync` sessizce başarısız olur ve anılar yalnızca bellekte kalır. Kota uyarısı/temizleme arayüzü istenirse 7. aşamada eklenebilir.
