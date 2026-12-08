using Microsoft.JSInterop;
using TontikMonopoly.Core.Models;
using TontikMonopoly.Core.Services;

namespace TontikMonopoly.Web.Services;

public class GameSession
{
    private const string StateKey = "state-v3";
    private const string TemplateKey = "template-v1";
    private readonly IJSRuntime _js;
    private readonly BackupTracker _backup;
    private bool _initialized;

    public GameEngine Engine { get; }
    public GameState State => Engine.State;
    public GameTemplate SavedTemplate { get; private set; } = TemplateRules.CreateDefault();
    public event Action? Changed;

    /// <summary>
    /// Çekilip henüz uygulanmamış kart. Sekmeler arasında gezinirken kaybolmasın
    /// diye oturumda tutulur; IndexedDB ve JSON dışa aktarmaya yazılmaz.
    /// </summary>
    public Card? PendingCard { get; set; }

    /// <summary>
    /// Uygulanan kartlar, geri alma açıklamasıyla eşleştirilerek tutulur. Bankacı bir kart
    /// uygulamasını geri alırsa kart yine "çekilmiş ama uygulanmamış" duruma döner; panel
    /// tekrar açılır ve kart kaybolmaz. Yalnızca bu oturumun belleğindedir.
    /// </summary>
    private readonly List<AppliedCard> _appliedCards = new();

    private sealed record AppliedCard(string UndoDescription, Card Card);

    /// <summary>
    /// Tek seferlik bilgi satırı. Oturum bitirilince ekran kurulum ekranına döndüğü için
    /// mesajı GameScreen gösteremez; duyuru burada tutulur ve kurulum ekranı bir kez basar.
    /// </summary>
    public string? Announcement { get; set; }

    /// <summary>
    /// Miras hedefi tur sonunda otomatik aşıldığında kurulum ekranında büyük başlık olarak
    /// basılan duyuru ("X kazandı! Hedefe ulaştı"). Diğer bitişlerde null kalır.
    /// </summary>
    public string? WinnerAnnouncement { get; set; }

    /// <summary>
    /// Depolama yazması başarısız olduğunda görünen uyarı. Eskiden hatalar sessizce yutuluyordu;
    /// kullanıcı işlemi yapıp cihazdan silinince kaybolacağını bilmiyordu. Boşsa uyarı basılmaz.
    /// </summary>
    public string? StorageError { get; private set; }

    public GameSession(IJSRuntime js, BackupTracker backup)
    {
        _js = js;
        _backup = backup;
        Engine = new GameEngine();
        Engine.StateChanged += HandleStateChanged;
        Engine.Undone += HandleUndone;
    }

    /// <summary>
    /// Kart uygulandıktan hemen sonra çağrılır. Son geri alma anlık görüntüsünün açıklaması
    /// ile kart eşleştirilir; o işlem geri alınırsa kart panele geri döner.
    /// </summary>
    public void RememberAppliedCard(Card card)
    {
        string? description = Engine.LastUndoDescription;
        if (string.IsNullOrEmpty(description))
            return;

        _appliedCards.RemoveAll(a => a.UndoDescription == description);
        _appliedCards.Add(new AppliedCard(description, card));
        while (_appliedCards.Count > GameEngine.MaxUndoSteps)
            _appliedCards.RemoveAt(0);
    }

    private void HandleUndone(string undoDescription)
    {
        int index = _appliedCards.FindLastIndex(a => a.UndoDescription == undoDescription);
        if (index < 0)
            return;

        var applied = _appliedCards[index];
        _appliedCards.RemoveAt(index);

        if (!State.IsSessionStarted || PendingCard is not null || State.PendingFinish is not null)
            return;

        // Kart desteye döndüyse çekiliş de geri alınmıştır; panel açılmaz.
        var deck = applied.Card.Type == CardType.Nasip ? State.NasipDeck : State.KamuFonuDeck;
        if (deck.Any(c => c.Id == applied.Card.Id))
            return;

        PendingCard = applied.Card;
        Changed?.Invoke();
    }

    public async Task InitializeAsync()
    {
        if (_initialized)
            return;

        _initialized = true;

        try
        {
            string? templateJson = await _js.InvokeAsync<string?>("tontik.get", TemplateKey);
            if (!string.IsNullOrWhiteSpace(templateJson))
                SavedTemplate = TemplateRules.Normalize(GameSerializer.FromJson<GameTemplate>(templateJson));
        }
        catch
        {
            // Şablon okunamazsa varsayılan şablonla devam edilir.
        }

        GameState? loaded = null;
        try
        {
            string? json = await _js.InvokeAsync<string?>("tontik.get", StateKey);
            if (!string.IsNullOrWhiteSpace(json))
                loaded = GameSerializer.FromJson(json);
        }
        catch
        {
            // IndexedDB kullanılamıyorsa oturum bellekte devam eder.
        }

        if (loaded is not null)
        {
            Engine.LoadState(loaded);
            if (!State.IsSessionStarted && TemplateRules.IsCustomized(SavedTemplate) && !Engine.IsTemplateCustomized)
                Engine.ApplyTemplate(SavedTemplate);
        }
        else if (TemplateRules.IsCustomized(SavedTemplate))
        {
            Engine.ApplyTemplate(SavedTemplate);
        }
    }

    /// <summary>
    /// Şablonu kurulum ekranındaki oturuma uygular ve cihazda varsayılan tahta olarak saklar.
    /// Oturum sürerken motor reddeder; o durumda cihaz kaydına da dokunulmaz.
    /// </summary>
    public async Task<OperationResult> ApplyTemplateAsync(GameTemplate template)
    {
        var result = Engine.ApplyTemplate(template);
        if (!result.Success)
            return result;

        await SaveTemplateAsync(Engine.CaptureTemplate());
        return result;
    }

    public async Task SaveTemplateAsync(GameTemplate template)
    {
        SavedTemplate = TemplateRules.Normalize(template);
        try
        {
            await _js.InvokeVoidAsync("tontik.set", TemplateKey, GameSerializer.ToJson(SavedTemplate));
            ClearStorageError();
        }
        catch
        {
            ReportStorageFailure("Tahta şablonu");
        }
    }

    public Task ExportTemplateAsync(GameTemplate template)
    {
        var clean = TemplateRules.Normalize(template);
        string slug = TemplateRules.FileSlug(clean.Name);
        return DownloadAsync($"tontikopoly-sablon-{slug}-{DateTime.Now:yyyyMMdd}.json", GameSerializer.ToJson(clean));
    }

    public async Task PersistAsync()
    {
        try
        {
            await _js.InvokeVoidAsync("tontik.set", StateKey, GameSerializer.ToJson(State));
            ClearStorageError();
        }
        catch
        {
            ReportStorageFailure("Oyun durumu");
        }
    }

    /// <summary>
    /// Depolama yazması başarısız olduğunda çağrılır. İşlem bellekte geçerli kalmaya devam eder,
    /// ama cihazdan silinirse kaybolur — kullanıcı bunu bildiği için uyarı gösterilir.
    /// </summary>
    public void ReportStorageFailure(string what)
    {
        StorageError = $"{what} bu cihaza kaydedilemedi. İşlem şimdilik yalnızca bu ekranda; " +
            "sayfayı yenilersen kaybolur. Oyun ekranındaki Dışa Aktar ile yedek alabilirsin.";
        Changed?.Invoke();
    }

    /// <summary>Bir sonraki yazma başarılı olunca uyarı kendiliğinden kalkar.</summary>
    public void ClearStorageError()
    {
        if (StorageError is null)
            return;

        StorageError = null;
        Changed?.Invoke();
    }

    public async Task ClearSavedAsync()
    {
        try
        {
            await _js.InvokeVoidAsync("tontik.remove", StateKey);
        }
        catch
        {
            // Kayıt silinemezse oturum bellekte yine başlar.
        }
    }

    public async Task<bool> ConfirmAsync(string message)
    {
        try
        {
            return await _js.InvokeAsync<bool>("confirm", message);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// JSON indirir. Uygulamadaki bütün dışa aktarmalar buradan geçtiği için indirilen her
    /// dosya "yedek alındı" olarak işaretlenir ve yedek hatırlatıcısı sıfırlanır.
    /// </summary>
    public async Task DownloadAsync(string fileName, string text)
    {
        try
        {
            await _js.InvokeVoidAsync("tontik.download", fileName, text);
            await _backup.MarkExportedAsync();
        }
        catch
        {
            // İndirme engellenirse işlem sessizce atlanır (ve yedek de sayılmaz).
        }
    }

    private void HandleStateChanged()
    {
        // Oturum sıfırlandıysa, yeni kayıt yüklendiyse ya da mod tasfiye bekliyorsa bekleyen kart geçersizdir.
        if (!State.IsSessionStarted || State.PendingFinish is not null)
            PendingCard = null;

        // Çekiliş geri alındıysa kart desteye döner; paneldeki kart artık "destede olan"
        // bir karttır ve uygulanmamalıdır. (Kartı uygulamak kartı ikinci kez devreye sokardı.)
        if (PendingCard is { } pending)
        {
            var deck = pending.Type == CardType.Nasip ? State.NasipDeck : State.KamuFonuDeck;
            if (deck.Any(card => card.Id == pending.Id))
                PendingCard = null;
        }

        Changed?.Invoke();
        _ = PersistAsync();
    }
}
