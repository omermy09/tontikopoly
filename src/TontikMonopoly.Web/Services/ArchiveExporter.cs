using TontikMonopoly.Core.Models;
using TontikMonopoly.Core.Services;

namespace TontikMonopoly.Web.Services;

/// <summary>
/// Dışa aktarmanın tek kaynağı: "Dışa Aktar", "Tüm Anıları Dışa Aktar" ve yedek hatırlatıcısı
/// aynı dosyaları üretsin diye dosya adı ve biçim burada belirlenir.
/// Her indirme <see cref="GameSession.DownloadAsync"/> üzerinden geçer ve yedek olarak sayılır.
/// </summary>
public class ArchiveExporter
{
    private readonly GameSession _session;
    private readonly PhotoStore _photos;
    private readonly HistoryStore _history;

    public ArchiveExporter(GameSession session, PhotoStore photos, HistoryStore history)
    {
        _session = session;
        _photos = photos;
        _history = history;
    }

    /// <summary>Cari oturumun durumu + fotoğrafları (TontikArchive).</summary>
    public Task ExportSessionAsync()
    {
        var archive = new TontikArchive
        {
            State = GameSerializer.Clone(_session.State),
            Photos = new Dictionary<int, string>(_photos.Snapshot())
        };

        return _session.DownloadAsync(
            $"tontikopoly-oturum-{DateTime.Now:yyyyMMdd-HHmm}.json",
            GameSerializer.ToJson(archive));
    }

    /// <summary>Tüm anılar (TontikHistoryArchive).</summary>
    public Task ExportHistoryAsync()
    {
        var archive = new TontikHistoryArchive { Memories = _history.Memories.ToList() };

        return _session.DownloadAsync(
            $"tontikopoly-gecmis-{DateTime.Now:yyyyMMdd-HHmm}.json",
            GameSerializer.ToJson(archive));
    }
}
