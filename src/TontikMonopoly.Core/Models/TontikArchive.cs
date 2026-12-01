namespace TontikMonopoly.Core.Models;

public class TontikArchive
{
    public string Type { get; set; } = "TontikopolyArsiv";
    public GameState State { get; set; } = new();
    public Dictionary<int, string> Photos { get; set; } = new();
}
