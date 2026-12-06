using TontikMonopoly.Core.Data;
using TontikMonopoly.Core.Models;

namespace TontikMonopoly.Core.Services;

public sealed record ModeRuleSet(
    GameMode Mode,
    string Name,
    bool TracksRounds,
    bool HasRoundLimit,
    bool HasWealthTarget,
    int PropertyValuePercent,
    int StructureWealthPercent)
{
    public bool ShowsWealth => TracksRounds;
}

public static class ModeRules
{
    public static ModeRuleSet For(GameMode mode) => mode switch
    {
        GameMode.Yildirim => new ModeRuleSet(
            GameMode.Yildirim, "Yıldırım",
            TracksRounds: true, HasRoundLimit: true, HasWealthTarget: false,
            PropertyValuePercent: GameData.KamuFonuSalePercent,
            StructureWealthPercent: GameData.HouseSaleRefundPercent),

        GameMode.Miras => new ModeRuleSet(
            GameMode.Miras, "Miras",
            TracksRounds: true, HasRoundLimit: false, HasWealthTarget: true,
            PropertyValuePercent: GameData.MirasPropertyWealthPercent,
            StructureWealthPercent: GameData.MirasStructureWealthPercent),

        _ => new ModeRuleSet(
            GameMode.Klasik, "Klasik",
            TracksRounds: false, HasRoundLimit: false, HasWealthTarget: false,
            PropertyValuePercent: GameData.KamuFonuSalePercent,
            StructureWealthPercent: GameData.HouseSaleRefundPercent)
    };
}
