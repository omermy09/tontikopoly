namespace TontikMonopoly.Core.Models;

public class GameState
{
    public List<Player> Players { get; set; } = new();
    public List<Property> Properties { get; set; } = new();
    public List<Card> NasipDeck { get; set; } = new();
    public List<Card> KamuFonuDeck { get; set; } = new();
    public List<GameLogEntry> GameLog { get; set; } = new();

    public bool IsSessionStarted { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.Now;
    public DateTime LastSaved { get; set; } = DateTime.Now;
    public string Version { get; set; } = "3.0";
}
