using TontikMonopoly.Core.Data;

namespace TontikMonopoly.Core.Models;

public class Property
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public PropertyType Type { get; set; }
    public PropertyColor Color { get; set; }
    public string ColorHex { get; set; } = "";
    public int Price { get; set; }

    public int BaseRent { get; set; }
    public int FullSetRent { get; set; }
    public int Rent1House { get; set; }
    public int Rent2Houses { get; set; }
    public int Rent3Houses { get; set; }
    public int Rent4Houses { get; set; }
    public int RentHotel { get; set; }
    public int HouseCost { get; set; }

    public int RailroadRent1 { get; set; }
    public int RailroadRent2 { get; set; }
    public int RailroadRent3 { get; set; }
    public int RailroadRent4 { get; set; }
    public int UtilityMultiplier1 { get; set; }
    public int UtilityMultiplier2 { get; set; }

    public int Houses { get; set; }
    public bool IsMortgaged { get; set; }
    public int? OwnerId { get; set; }

    public bool HasOwner => OwnerId.HasValue;
    public bool CanBuildHouse => Type == PropertyType.Arsa && !IsMortgaged && Houses < GameData.MaxBuildingLevel;
    public bool IsKonak => Houses == GameData.MaxBuildingLevel;

    public int MortgageValue => Price * GameData.MortgageRatePercent / 100;

    public int UnmortgageCost =>
        MortgageValue + (int)Math.Ceiling(MortgageValue * GameData.UnmortgageFeePercent / 100.0);

    public int KamuFonuSaleValue =>
        (int)Math.Ceiling(Price * GameData.KamuFonuSalePercent / 100.0);
}
