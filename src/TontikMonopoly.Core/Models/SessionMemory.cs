using System.Text.Json.Serialization;

namespace TontikMonopoly.Core.Models;

public class SessionMemory
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    /// <summary>
    /// Bitiş anı. Bilerek varsayılanı boş: bir JSON'da bu alan yoksa kayıt anı değildir
    /// (ör. cari oturum yedeği), ve içe aktarma bunu "geçersiz" sayar.
    /// Gerçek anıyı yalnızca GameEngine.EndSession üretir ve tarihi o zaman yazar.
    /// </summary>
    public DateTime EndedAt { get; set; }
    public int? WinnerId { get; set; }
    public string WinnerName { get; set; } = "";

    /// <summary>Tek kazananda tek eleman, beraberlikte tüm kazananlar. Eski kayıtlarda WinnerId'den türetilir.</summary>
    public List<int> WinnerIds { get; set; } = new();

    /// <summary>Yıldırım/Miras tasfiye dökümü (varsa). Klasik manuel bitişte boştur.</summary>
    public List<WealthBreakdown>? FinalWealth { get; set; }

    /// <summary>
    /// Miras otomatik hedef bitişindeki duyuru ("X kazandı! Hedefe ulaştı"; eşit liderlikte "X &amp; Y ...").
    /// Diğer bitişlerde ve eski kayıtlarda null kalır.
    /// </summary>
    public string? WinnerAnnouncement { get; set; }

    public GameState State { get; set; } = new();
    public Dictionary<int, string> Photos { get; set; } = new();

    [JsonIgnore]
    public IReadOnlyList<int> EffectiveWinnerIds =>
        WinnerIds is { Count: > 0 }
            ? WinnerIds
            : WinnerId is int id ? new[] { id } : Array.Empty<int>();
}
