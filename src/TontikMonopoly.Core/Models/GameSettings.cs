using TontikMonopoly.Core.Data;

namespace TontikMonopoly.Core.Models;

/// <summary>Şablonla özelleştirilebilen temel tutarlar; varsayılanlar GameData'dan gelir.</summary>
public class GameSettings
{
    public int StartMoney { get; set; } = GameData.StartMoney;
    public int PassStartBonus { get; set; } = GameData.PassStartBonus;
    public int KodesFine { get; set; } = GameData.KodesFine;

    public void Normalize()
    {
        StartMoney = Math.Clamp(StartMoney, GameData.MinStartMoney, GameData.MaxStartMoney);
        PassStartBonus = Math.Clamp(PassStartBonus, GameData.MinPassStartBonus, GameData.MaxPassStartBonus);
        KodesFine = Math.Clamp(KodesFine, GameData.MinKodesFine, GameData.MaxKodesFine);
    }
}
