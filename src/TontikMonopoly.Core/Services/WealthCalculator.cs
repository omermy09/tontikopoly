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
