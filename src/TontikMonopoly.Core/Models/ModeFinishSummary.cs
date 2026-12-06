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

    public bool IsTie => WinnerIds.Count > 1;
}
