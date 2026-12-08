using TontikMonopoly.Core.Data;

namespace TontikMonopoly.Core.Models;

public class GameState
{
    public List<Player> Players { get; set; } = new();
    public List<Property> Properties { get; set; } = new();
    public List<Card> NasipDeck { get; set; } = new();
    public List<Card> KamuFonuDeck { get; set; } = new();
    public List<GameLogEntry> GameLog { get; set; } = new();

    /// <summary>Tahta/şablon adı (varsayılan: Tontikopoly).</summary>
    public string BoardName { get; set; } = GameData.DefaultBoardName;
    public GameSettings Settings { get; set; } = new();

    /// <summary>
    /// Özelleştirilmiş ana kart setleri; deste tükenince yenileme bunlardan yapılır.
    /// Eski kayıtlarda boş/null olabilir; o zaman GameData varsayılanları kullanılır.
    /// </summary>
    public List<Card>? NasipCardSet { get; set; }
    public List<Card>? KamuFonuCardSet { get; set; }

    public GameMode Mode { get; set; } = GameMode.Klasik;
    public int CurrentRound { get; set; } = 1;
    public int TargetRounds { get; set; } = GameData.YildirimDefaultRounds;
    public int TargetWealth { get; set; } = GameData.MirasDefaultTargetWealth;

    /// <summary>Tur sayacını ilerleten bankacı (ilk oyuncu). Oturum başlarken sabitlenir.</summary>
    public int FirstPlayerId { get; set; }

    /// <summary>Eşitlikte "Devam" denildikten sonra true; her tur sonunda tek lider kazanır.</summary>
    public bool IsOvertime { get; set; }

    /// <summary>
    /// Tur sonunda mod bittiğinde tasfiye öncesi döküm ve kazanan(lar). Yıldırım onay/uzatma bekler;
    /// Miras'ta AutoFinish=true olur ve arayüz elle onay almadan tasfiye + anı kaydını tamamlar.
    /// </summary>
    public ModeFinishSummary? PendingFinish { get; set; }

    public bool IsSessionStarted { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.Now;
    public DateTime LastSaved { get; set; } = DateTime.Now;
    public string Version { get; set; } = "3.2";
}
