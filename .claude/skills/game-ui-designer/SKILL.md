---
name: game-ui-designer
description: Tontikopoly dijital bankacı paneli için modern, responsive Blazor arayüzü tasarlar.
---

# Game UI Designer — Tontikopoly

Tontikopoly bir tahta çizici değil, **masadaki oyunun dijital bankacı panelidir**. Arayüz önce bankacının işini hızlandırır; tahta görünümü ancak kullanıcı isterse eklenir.

## 1. Ekran Akışı

1. **Kurulum:** 2–6 oyuncu ekleme, opsiyonel fotoğraf, oyunu başlatma.
2. **Oyun paneli:**
   - Üst şerit: tüm oyuncular, bakiye, konum, Kodes/iflas/çıkış kartı rozetleri.
   - Sol panel: aktif oyuncu, zar, hareket, satın alma/Kodes aksiyonları, manuel işlem.
   - Orta panel: 40 karenin renk gruplarına göre listesi, sahiplik, ev/konak, ipotek ve hızlı işlemler.
   - Sağ panel: işlem günlüğü (en yeni üstte).
   - Kalıcı olmayan katmanlar: satın alma teklifi ve Nasip/Kamu Fonu kartı modalları.
3. **Ayarlar:** Yeni oyun, JSON dışa/içe aktarma.

## 2. Bileşen Yapısı (Blazor)

```
src/TontikMonopoly.Web/
  Pages/Home.razor              → oturumu yükler, kurulum/oyun ekranını seçer
  Components/SetupScreen.razor  → oyuncu ekleme, fotoğraf, başlat
  Components/GameScreen.razor   → bankacı paneli
  Components/PlayerAvatar.razor → fotoğraf veya baş harf avatarı
  Services/GameSession.cs       → engine + IndexedDB kaydı
  Services/PhotoStore.cs        → fotoğraflar (IndexedDB, cihazda kalır)
  Services/UiPalette.cs         → oyuncu vurgu renkleri
  wwwroot/css/app.css           → tasarım belirteçleri ve düzen
```

- Bileşenler `GameSession`/`PhotoStore` enjekte eder; iş kuralı yazmaz, `GameEngine` metodunu çağırır.
- Durum değişince `GameEngine.StateChanged` → `GameSession.Changed` → `StateHasChanged`.
- Yeni bir ekran için önce mevcut bileşen/klasör kullanılır; yeni kütüphane eklenmez.

## 3. Görsel Kimlik

```css
:root {
  --bg: #f4f1ea;
  --panel: #fffdf8;
  --panel-2: #f8f3e9;
  --ink: #1c1917;
  --muted: #78716c;
  --line: #e2dacb;
  --accent: #0f766e;
  --accent-ink: #f0fdfa;
  --accent-soft: #ccfbf1;
  --money: #15803d;
  --danger: #b91c1c;
  --radius: 18px;
  --shadow: 0 14px 34px rgba(28, 25, 23, .09);
  --font-display: "Segoe UI", "Inter", system-ui, sans-serif;
  --font-body: "Segoe UI", "Inter", system-ui, sans-serif;
}
```

- Koyu tema `@media (prefers-color-scheme: dark)` altında aynı değişkenleri yeniden tanımlar; bileşende ham hex tekrar etme.
- Mülk renkleri `GameData.ColorHex` değerlerinden gelir. Tahta renkleri: Kahverengi `#8B4513`, Açık Mavi `#38BDF8`, Pembe `#EC4899`, Turuncu `#F97316`, Kırmızı `#EF4444`, Sarı `#EAB308`, Yeşil `#22C55E`, Lacivert `#1E3A8A`; Nasip `#F59E0B`, Kamu Fonu `#06B6D4`, Uğrak Noktası `#64748B`, Kodes/Vergi `#DC2626`.
- Para: yarı kalın, `font-variant-numeric: tabular-nums`.
- Oyuncu ayırt edici rengi `UiPalette` sırasından gelir; oyuncu kimliği asıl olarak **fotoğraf + isim** ile gösterilir.

## 4. Responsive ve Erişilebilirlik

- Masaüstünde üç sütun: `minmax(290px, 360px) minmax(0, 1fr) minmax(290px, 350px)`.
- ≤1080px: iki sütun, günlük tam genişlik. ≤700px: tek sütun, oyuncu şeridi yatay kaydırmalı.
- Dokunma hedefleri en az 42–44px; `+`/`−` gibi ikon düğmelerde `title` ve `aria-label` zorunlu.
- Kontrast ≥ 4.5:1; modal `role="dialog"` + `aria-modal="true"`.
- `prefers-reduced-motion: reduce` altında tüm animasyon/geçişler kapatılır.

## 5. Etkileşim Kuralları

- Zar: iki büyük kutu, sonuç ve toplam; çift zar rozeti. 3 çift zar sonucu doğrudan Kodes'e gider ve hareket düğmesi çıkmaz.
- Satın alma: modal; bakiye yetmiyorsa "Satın Al" kapalı; vazgeçince mülk sahipsiz (Kamu Fonu'nda) kalır.
- Nasip/Kamu Fonu: kart modalı kullanıcı "Tamam" diyene kadar kapanmaz; kart etkisi motor tarafından zaten uygulanmıştır.
- Kodes: "50 TL Öde", "Çıkış Kartı Kullan", "Zar At (Çift)"; kart ve para yoksa deneme sayacı görünür.
- Mülk işlemleri yalnızca sahibi aktif oyuncuysa görünür: ev/konak kur–sat, ipotek–kaldır, Kamu Fonu'na sat.
- Manuel bakiye düzeltmesi ve oyuncular arası transfer katlanır panelde durur; her işlem günlüğe yazılır.
- Para değerleri `N0` biçiminde ve **TL** ekiyle gösterilir; kuruş yoktur.

## 6. Terminoloji ve Dil

- Para = **Tontik Lirası (TL)**; şans kartı = **Nasip**; ortak havuz = **Kamu Fonu**; hapis = **Kodes**.
- "Faiz" yok; ipotek geri alımında **işlem ücreti** denir.
- Tüm arayüz metinleri Türkçedir. "Kasa", "hapis", "şans", "chance", "jail" hiçbir metinde geçmez.
- Kare numarası metinde 1 tabanlı ("11. kare"), kodda 0 tabanlı (`10`) — ikisi aynı karedir.

## 7. Performans ve Sadelik

- Harici UI kütüphanesi, CSS framework, ikon fontu veya büyük asset yok; Bootstrap/React/Vue kullanılmaz.
- Animasyonlar yalnızca `transform`/`opacity` üzerinden; layout tetikleyen animasyon yok.
- Görseller yalnızca kullanıcı fotoğraflarıdır; boyut sınırı UI'da kontrol edilir ve cihazda saklanır.
- Ses yoktur; hafif CSS geçişleri yeterlidir.
