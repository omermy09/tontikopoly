using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System.Text.Json;

namespace TontikMonopoly.Web.Services;

/// <summary>
/// Oyuncu fotoğrafları. Sunucuya gitmez, tarayıcıda (IndexedDB) saklanır.
/// Seçilen fotoğraf saklanmadan önce avatar boyutuna küçültülür: telefon fotoğrafları 2–5 MB,
/// ham saklanırsa hem fotoğraf deposu hem her anının içindeki kopya şişiyor.
/// </summary>
public class PhotoStore
{
    private const string PhotosKey = "photos";

    /// <summary>Önceki oturumdan gelen fotoğrafların oyuncu kimlikleri. Kurulum ekranı bu
    /// işareti görüp "koru / yenile" panosunu gösterir; sayfa yenilense de korunur.</summary>
    private const string CarriedKey = "photos-carried";

    /// <summary>Seçilen dosyanın kabul edilen üst sınırı. Saklanan veri değil, telefon
    /// kamerasından gelen kaba dosyadır; o yüzden geniş.</summary>
    private const int MaxUploadBytes = 10 * 1024 * 1024;

    /// <summary>Saklanan verinin üst sınırı. Küçültme normalde 30–60 KB üretir; bu sınır
    /// küçültmenin çalışmadığı tarayıcılarda depoyu şişirmemek için güvenlik ağıdır.</summary>
    private const int MaxStoredBytes = 300 * 1024;

    /// <summary>Avatarlar 40–64 piksel; retina ve olası büyük gösterimler için pay bırakılır.</summary>
    private const int MaxAvatarSide = 512;
    private const double JpegQuality = 0.82;

    private readonly IJSRuntime _js;
    private readonly GameSession _session;
    private readonly Dictionary<int, string> _photos = new();
    private readonly HashSet<int> _carried = new();
    private bool _loaded;

    public PhotoStore(IJSRuntime js, GameSession session)
    {
        _js = js;
        _session = session;
    }

    /// <summary>
    /// Fotoğraf deposu değiştiğinde tetiklenir. Avatarlar fotoğrafı depodan okur ve kendi
    /// parametreleri değişmediği için ebeveynden çizimi onlara uğramaz; bu olay olmadan yüklenen
    /// fotoğraf ekrana ancak sekme değişince/sayfa yenilenince yansır.
    /// Fotoğraf oyun durumu değildir, bu yüzden GameSession.Changed bilinçli olarak kullanılmaz.
    /// </summary>
    public event Action? Changed;

    public string? Get(int playerId) => _photos.TryGetValue(playerId, out var url) ? url : null;

    /// <summary>Bu fotoğraf önceki oturumdan mı geldi (bu oturumda henüz yenilenmedi)?</summary>
    public bool HasCarriedOver(int playerId) => _carried.Contains(playerId);

    public int CarriedOverCount => _carried.Count;

    public IReadOnlyDictionary<int, string> Snapshot() => new Dictionary<int, string>(_photos);

    /// <summary>
    /// Fotoğraf seçim alanının kimliği. Aynı değer hem arayüzdeki data-tontik-photo özelliğine
    /// yazılır hem küçültme çağrısına verilir; iki tarafın ayrı ayrı yazmaması için tek yer.
    /// </summary>
    public static string InputKey(int playerId, string kind) => $"p{playerId}-{kind}";

    public async Task LoadAsync()
    {
        if (_loaded)
            return;

        _loaded = true;

        try
        {
            string? json = await _js.InvokeAsync<string?>("tontik.get", PhotosKey);
            if (!string.IsNullOrWhiteSpace(json))
            {
                var map = JsonSerializer.Deserialize<Dictionary<int, string>>(json);
                if (map != null)
                {
                    _photos.Clear();
                    foreach (var pair in map)
                        _photos[pair.Key] = pair.Value;
                }
            }

            string? carriedJson = await _js.InvokeAsync<string?>("tontik.get", CarriedKey);
            if (!string.IsNullOrWhiteSpace(carriedJson))
            {
                var ids = JsonSerializer.Deserialize<List<int>>(carriedJson);
                if (ids != null)
                {
                    _carried.Clear();
                    foreach (int playerId in ids)
                        if (_photos.ContainsKey(playerId))
                            _carried.Add(playerId);
                }
            }
        }
        catch
        {
            // Fotoğraf kaydı okunamazsa baş harf avatarı kullanılır.
        }
    }

    public async Task SetAsync(int playerId, string dataUrl)
    {
        _photos[playerId] = dataUrl;
        bool carriedChanged = _carried.Remove(playerId);

        await SaveAsync();
        if (carriedChanged)
            await SaveCarriedAsync();

        Changed?.Invoke();
    }

    /// <summary>
    /// Seçilen dosyayı avatar boyutuna küçültüp saklar. Sorun yoksa null döner; aksi hâlde
    /// kullanıcıya gösterilecek Türkçe açıklama döner.
    /// </summary>
    public async Task<string?> SetFromFileAsync(int playerId, InputFileChangeEventArgs e, string inputKey)
    {
        IBrowserFile file = e.File;

        if (file.Size > MaxUploadBytes)
            return $"Fotoğraf {MaxUploadBytes / (1024 * 1024)} MB'tan küçük olmalı.";

        ShrunkPhoto? shrunk = null;

        try
        {
            shrunk = await _js.InvokeAsync<ShrunkPhoto?>("tontik.shrinkImage", inputKey, MaxAvatarSide, JpegQuality);
        }
        catch
        {
            // Küçültme bu tarayıcıda çalışmadı; dosya zaten küçükse aşağıda olduğu gibi saklanır.
        }

        if (shrunk is { Ok: true } && !string.IsNullOrEmpty(shrunk.DataUrl))
        {
            if (shrunk.Bytes > MaxStoredBytes)
                return "Fotoğraf küçültüldü ama yine de büyük görünüyor; başka bir kare dene.";

            await SetAsync(playerId, shrunk.DataUrl);
            return null;
        }

        if (file.Size <= MaxStoredBytes)
            return await StoreAsIsAsync(playerId, file);

        return shrunk?.Error ?? "Fotoğraf okunamadı; başka bir fotoğraf dene.";
    }

    public async Task RemoveAsync(int playerId)
    {
        bool removedPhoto = _photos.Remove(playerId);
        bool removedCarried = _carried.Remove(playerId);

        if (!removedPhoto && !removedCarried)
            return;

        if (removedPhoto)
            await SaveAsync();
        if (removedCarried)
            await SaveCarriedAsync();

        Changed?.Invoke();
    }

    public async Task ReplaceAsync(IReadOnlyDictionary<int, string> photos)
    {
        _photos.Clear();
        foreach (var pair in photos)
            _photos[pair.Key] = pair.Value;

        bool hadCarried = _carried.Count > 0;
        _carried.Clear();

        await SaveAsync();
        if (hadCarried)
            await SaveCarriedAsync();

        Changed?.Invoke();
    }

    public async Task ClearAsync()
    {
        _photos.Clear();

        bool hadCarried = _carried.Count > 0;
        _carried.Clear();

        await SaveAsync();
        if (hadCarried)
            await SaveCarriedAsync();

        Changed?.Invoke();
    }

    /// <summary>
    /// Oturum kapandığında çağrılır: eldeki fotoğraflar "önceki oturumdan" işaretlenir.
    /// Kurulum ekranı bu işareti görüp koru/yenile panosunu gösterir; hiçbir fotoğraf silinmez.
    /// </summary>
    public async Task MarkCarriedOverAsync()
    {
        _carried.Clear();
        foreach (int playerId in _photos.Keys)
            _carried.Add(playerId);

        await SaveCarriedAsync();
        Changed?.Invoke();
    }

    /// <summary>Bankacı "olduğu gibi kalsın" dedi: işaretler silinir, fotoğraflar kalır.</summary>
    public async Task KeepCarriedOverAsync()
    {
        if (_carried.Count == 0)
            return;

        _carried.Clear();
        await SaveCarriedAsync();
        Changed?.Invoke();
    }

    /// <summary>Yalnızca işaretli (önceki oturumdan gelen) fotoğrafları siler; avatarlar baş harfe döner.</summary>
    public async Task ClearCarriedOverPhotosAsync()
    {
        if (_carried.Count == 0)
            return;

        foreach (int playerId in _carried.ToList())
            _photos.Remove(playerId);

        _carried.Clear();
        await SaveAsync();
        await SaveCarriedAsync();
        Changed?.Invoke();
    }

    /// <summary>Küçültmenin mümkün olmadığı tarayıcılarda yedek yol: zaten küçük olan dosyayı olduğu gibi sakla.</summary>
    private async Task<string?> StoreAsIsAsync(int playerId, IBrowserFile file)
    {
        try
        {
            await using var stream = file.OpenReadStream(MaxStoredBytes);
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory);

            string contentType = string.IsNullOrWhiteSpace(file.ContentType) ? "image/jpeg" : file.ContentType;
            await SetAsync(playerId, $"data:{contentType};base64,{Convert.ToBase64String(memory.ToArray())}");
            return null;
        }
        catch
        {
            return "Fotoğraf okunamadı.";
        }
    }

    private async Task SaveAsync()
    {
        try
        {
            await _js.InvokeVoidAsync("tontik.set", PhotosKey, JsonSerializer.Serialize(_photos));
        }
        catch
        {
            // Depolama başarısız olursa fotoğraf yalnızca bellekte kalır; kullanıcı bilmeli.
            _session.ReportStorageFailure("Oyuncu fotoğrafları");
        }
    }

    private async Task SaveCarriedAsync()
    {
        try
        {
            await _js.InvokeVoidAsync("tontik.set", CarriedKey, JsonSerializer.Serialize(_carried.OrderBy(id => id).ToList()));
        }
        catch
        {
            _session.ReportStorageFailure("Fotoğraf bilgisi");
        }
    }

    /// <summary>tontik.shrinkImage dönüşü. Ok=false ise Error kullanıcıya gösterilir.</summary>
    private sealed record ShrunkPhoto(bool Ok, string? DataUrl, string? Error, int Bytes);
}
