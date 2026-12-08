using TontikMonopoly.Core.Data;
using TontikMonopoly.Core.Models;

namespace TontikMonopoly.Web.Services;

/// <summary>
/// Kira türü etiketleri. Kira hesaplayıcının seçenekleri ile kart ekranındaki
/// yönlendirme aynı metni kullanır; terimler burada tek kaynaktır.
/// </summary>
public static class RentTypeLabels
{
    public static string Of(RentModifier modifier) => modifier switch
    {
        RentModifier.NasipUgrakNoktasi => $"Nasip 6–7 · Uğrak {GameData.RatioText(GameData.UgrakNoktasiCardRentPercent)} kat",
        RentModifier.NasipKamuHizmeti => "Nasip 8 · Kamu Hizmeti 10 kat",
        _ => "Normal"
    };
}
