using Microsoft.JSInterop;
using TontikMonopoly.Core.Services;

namespace TontikMonopoly.Web.Services;

/// <summary>
/// Tarayıcı depolamasının durumu ve yedek hatırlatması.
///
/// Tarayıcı verisi tarayıcının insafındadır; bir web sayfası "asla silinmez" garantisi veremez.
/// Yapılabilecek en güçlü şey kalıcılık izni (navigator.storage.persist()): MDN'e göre tarayıcının
/// otomatik silme mekanizmaları (düşük yer tahliyesi ve Safari'nin "7 gün açılmadı" kuralı)
/// kalıcılık izni verilmiş origin'lere uygulanmaz. Kalan tek gerçek riskler kullanıcının kendisinin
/// site verisini temizlemesi, gizli sekme ve cihazın sıfırlanmasıdır; onların çaresi indirilen JSON.
///
/// Hatırlatma zamanlayıcıyla değil **olayla** çalışır: içerik değişince (yeni oturum başladı ya da
/// bir oturum anı olarak kapandı) yeniden görünür; kullanıcı ilgilendiyse o içerik durumundan sonra
/// bir daha görünmez. Böylece "14 gün oldu mu?" gibi keyfi sayılar yok.
/// </summary>
public class BackupTracker
{
    private const string Key = "backup-v1";

    private readonly IJSRuntime _js;
    private bool _loaded;

    public BackupTracker(IJSRuntime js) => _js = js;

    /// <summary>Yedek/kalıcılık durumu değiştiğinde tetiklenir.</summary>
    public event Action? Changed;

    public DateTime? LastExportAt { get; private set; }

    /// <summary>Kullanıcının şeridi kapattığı (ya da yedeklediği) içerik durumu.</summary>
    public int HandledStamp { get; private set; } = -1;

    /// <summary>
    /// Şimdiki içerik durumu: arayüz günceller (bkz. Home.ContentStamp). Şerit bu değer
    /// değiştiğinde yeniden görünür; oyun içi her işlem değiştirmez, yalnızca yeni oturum
    /// başlamak ya da bir oturumun anı olarak kapanması değiştirir.
    /// </summary>
    public int ContentStamp { get; set; }

    /// <summary>Kalıcılık izni verildi mi; null = henüz tarayıcıya sorulmadı.</summary>
    public bool? IsPersistent { get; private set; }

    /// <summary>
    /// Şerit görünsün mü: içerik var, kalıcılık izni yok ve kullanıcı bu içerik durumu için
    /// henüz bir şey yapmadı (kalıcı yaptı / yedek aldı / kapattı).
    /// </summary>
    public bool IsDue(bool hasContent) =>
        hasContent &&
        IsPersistent != true &&
        HandledStamp != ContentStamp;

    public string StatusText => LastExportAt is null
        ? "Henüz yedek dosyası indirmedin."
        : $"Son yedek: {LastExportAt:dd.MM.yyyy}.";

    public async Task LoadAsync()
    {
        if (_loaded)
            return;

        _loaded = true;

        try
        {
            string? json = await _js.InvokeAsync<string?>("tontik.get", Key);
            if (string.IsNullOrWhiteSpace(json))
                return;

            var snapshot = GameSerializer.FromJson<Snapshot>(json);
            if (snapshot is null)
                return;

            LastExportAt = snapshot.LastExportAt;
            HandledStamp = snapshot.HandledStamp;
        }
        catch
        {
            // Okunamazsa hatırlatıcı ilk durumdan devam eder; veri kaybı değil.
        }
    }

    /// <summary>Bir JSON indirildi: yedek alındı ve şerit bu içerik durumu için kapandı.</summary>
    public async Task MarkExportedAsync()
    {
        LastExportAt = DateTime.Now;
        HandledStamp = ContentStamp;
        await SaveAsync();
        Changed?.Invoke();
    }

    /// <summary>Kullanıcı şeridi kapattı; içerik değişene kadar bir daha gösterilmez.</summary>
    public async Task DismissAsync()
    {
        HandledStamp = ContentStamp;
        await SaveAsync();
        Changed?.Invoke();
    }

    /// <summary>Kalıcılık durumunu tarayıcıdan okur (açılışta bir kez).</summary>
    public async Task RefreshPersistenceAsync()
    {
        try
        {
            IsPersistent = await _js.InvokeAsync<bool>("tontik.storageStatus");
        }
        catch
        {
            IsPersistent = null;
        }
    }

    /// <summary>
    /// Kalıcılık izni ister. Tarayıcı izin verirse otomatik silme devre dışı kalır.
    /// Kullanıcı dokunuşundan çağrılmalı: bazı tarayıcılar etkileşim olmadan vermez.
    /// </summary>
    public async Task<bool> RequestPersistentAsync()
    {
        try
        {
            IsPersistent = await _js.InvokeAsync<bool>("tontik.persistStorage");
        }
        catch
        {
            IsPersistent = false;
        }

        Changed?.Invoke();
        return IsPersistent == true;
    }

    private async Task SaveAsync()
    {
        try
        {
            DateTime? lastExportAt = LastExportAt;
            int handledStamp = HandledStamp;
            await _js.InvokeVoidAsync("tontik.set", Key, GameSerializer.ToJson(new Snapshot
            {
                LastExportAt = lastExportAt,
                HandledStamp = handledStamp
            }));
        }
        catch
        {
            // Yalnızca hatırlatma durumu; kaybolursa hatırlatıcı yeniden çalışır.
        }
    }

    private sealed class Snapshot
    {
        public DateTime? LastExportAt { get; set; }
        public int HandledStamp { get; set; } = -1;
    }
}
