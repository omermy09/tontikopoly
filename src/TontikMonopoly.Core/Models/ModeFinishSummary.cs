using System.Text.Json.Serialization;

namespace TontikMonopoly.Core.Models;

/// <summary>
/// Tur sonunda mod bitiş koşulu oluştuğunda tasfiye öncesi bekleyen sonuç.
/// GameState içinde tutulur; sayfa yenilenirse bitiş kararı kaybolmaz, geri almayla kalkar.
/// </summary>
public sealed class ModeFinishSummary
{
    public string Reason { get; set; } = "";
    public int CompletedRound { get; set; }
    public List<int> WinnerIds { get; set; } = new();
    public List<WealthBreakdown> Standings { get; set; } = new();

    /// <summary>
    /// Miras hedef bitişi: kullanıcıdan tasfiye/uzatma onayı beklenmez; arayüz duyuruyu gösterirken
    /// tasfiye + anı kaydı + kutlama otomatik yürütülür (tepede eşitlik varsa ortak kazananlarla).
    /// Yıldırım'da false kalır ve mevcut onay / uzatma akışı korunur.
    /// </summary>
    public bool AutoFinish { get; set; }

    public bool IsTie => WinnerIds.Count > 1;

    [JsonIgnore]
    public string WinnerLabel => string.Join(" & ", Standings
        .Where(s => WinnerIds.Contains(s.PlayerId))
        .Select(s => s.PlayerName));

    /// <summary>Miras otomatik hedef duyurusu: "X kazandı! Hedefe ulaştı" (ortak liderlikte "X &amp; Y kazandı! Hedefe ulaştı").</summary>
    [JsonIgnore]
    public string TargetWinAnnouncement => $"{WinnerLabel} kazandı! Hedefe ulaştı";

    [JsonIgnore]
    public int TopWealth => Standings
        .Where(s => WinnerIds.Contains(s.PlayerId))
        .Select(s => s.NetWealth)
        .FirstOrDefault();
}
