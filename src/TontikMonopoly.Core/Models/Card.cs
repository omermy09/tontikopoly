namespace TontikMonopoly.Core.Models;

public class Card
{
    public int Id { get; set; }
    public CardType Type { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public CardActionType ActionType { get; set; }
    public int TargetPosition { get; set; }
    public int MoneyAmount { get; set; }
    public int HouseCost { get; set; }
    public int HotelCost { get; set; }
}
