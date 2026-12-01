namespace TontikMonopoly.Core.Models;

public class GameLogEntry
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public int PlayerId { get; set; }
    public string PlayerName { get; set; } = "";
    public GameActionType ActionType { get; set; }
    public string Description { get; set; } = "";
    public int Amount { get; set; }
    public int PropertyId { get; set; }
}
