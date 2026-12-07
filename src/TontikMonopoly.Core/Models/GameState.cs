using TontikMonopoly.Core.Data;

namespace TontikMonopoly.Core.Models;

public class GameState
{
    public List<Player> Players { get; set; } = new();
    public List<Property> Properties { get; set; } = new();
    public List<Card> NasipDeck { get; set; } = new();
    public List<Card> KamuFonuDeck { get; set; } = new();
    public List<GameLogEntry> GameLog { get; set; } = new();

    public GameMode Mode { get; set; } = GameMode.Klasik;
    public int CurrentRound { get; set; } = 1;
    public int TargetRounds { get; set; } = GameData.YildirimDefaultRounds;
    public int TargetWealth { get; set; } = GameData.MirasDefaultTargetWealth;

    /// <summary>Tur sayacını ilerleten bankacı (ilk oyuncu). Oturum başlarken sabitlenir.</summary>
    public int FirstPlayerId { get; set; }

    /// <summary>Eşitlikte "Devam" denildikten sonra true; her tur sonunda tek lider kazanır.</summary>
    public bool IsOvertime { get; set; }

    /// <summary>Tur sonunda mod bittiğinde tasfiye öncesi bekleyen döküm ve kazanan(lar).</summary>
    public ModeFinishSummary? PendingFinish { get; set; }

    public bool IsSessionStarted { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.Now;
    public DateTime LastSaved { get; set; } = DateTime.Now;
    public string Version { get; set; } = "3.1";
}
