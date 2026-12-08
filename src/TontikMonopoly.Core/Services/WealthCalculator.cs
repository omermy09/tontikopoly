using TontikMonopoly.Core.Models;

namespace TontikMonopoly.Core.Services;

public static class WealthCalculator
{
    public static int PercentValue(int amount, int percent) =>
        (int)Math.Ceiling(amount * percent / 100.0);

    public static WealthBreakdown Calculate(Player player, IReadOnlyList<Property> properties, ModeRuleSet rules)
    {
        int propertyValue = 0;
        int structureValue = 0;
        int mortgageCost = 0;
        var labels = new List<string>();

        foreach (var property in properties)
        {
            if (property.OwnerId != player.Id || property.Type == PropertyType.OzelKare)
                continue;

            propertyValue += PercentValue(property.Price, rules.PropertyValuePercent);

            if (property.Type == PropertyType.Arsa && property.Houses > 0)
                structureValue += property.Houses * PercentValue(property.HouseCost, rules.StructureWealthPercent);

            if (property.IsMortgaged)
                mortgageCost += property.UnmortgageCost;

            labels.Add(PropertyLabel(property));
        }

        return new WealthBreakdown(
            player.Id,
            player.Name,
            player.Balance,
            propertyValue,
            structureValue,
            mortgageCost,
            rules.PropertyValuePercent,
            rules.StructureWealthPercent,
            labels);
    }

    /// <summary>
    /// Canlı Servet Tablosu: Miras'ta (servet hedefi olan mod) hedef kontrolü ve kazanan seçimiyle
    /// birebir aynı <see cref="Calculate"/> net serveti; Klasik ve Yıldırım'da nakit + tam tapu fiyatı (Price).
    /// Azalan toplam; eşitlikte nakit fazla olan, tam eşitlikte oturma sırası (PlayerId) korunur.
    /// </summary>
    public static IReadOnlyList<BoardWealthEntry> CalculateBoardStanding(
        IEnumerable<Player> players,
        IReadOnlyList<Property> properties,
        ModeRuleSet rules)
    {
        return players
            .Select(player => rules.HasWealthTarget
                ? FromNetWealth(Calculate(player, properties, rules))
                : FromDeedPrice(player, properties))
            .OrderByDescending(row => row.Total)
            .ThenByDescending(row => row.Balance)
            .ThenBy(row => row.PlayerId)
            .ToList();
    }

    private static BoardWealthEntry FromNetWealth(WealthBreakdown wealth) =>
        new(
            wealth.PlayerId,
            wealth.PlayerName,
            wealth.Balance,
            wealth.PropertyValue,
            wealth.OwnedPropertyCount,
            wealth.StructureValue,
            wealth.MortgageCost,
            UsesNetWealth: true,
            wealth.PropertyValuePercent,
            wealth.StructureValuePercent);

    private static BoardWealthEntry FromDeedPrice(Player player, IReadOnlyList<Property> properties)
    {
        var owned = properties
            .Where(p => p.OwnerId == player.Id && p.Type != PropertyType.OzelKare)
            .ToList();
        return new BoardWealthEntry(
            player.Id,
            player.Name,
            player.Balance,
            owned.Sum(p => p.Price),
            owned.Count);
    }

    private static string PropertyLabel(Property property)
    {
        string label = property.Name;
        if (property.IsKonak)
            label += " · konak";
        else if (property.Houses > 0)
            label += $" · {property.Houses} ev";
        if (property.IsMortgaged)
            label += " · ipotekli";
        return label;
    }
}
