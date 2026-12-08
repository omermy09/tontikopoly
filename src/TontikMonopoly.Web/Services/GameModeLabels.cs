using TontikMonopoly.Core.Models;

namespace TontikMonopoly.Web.Services;

public static class GameModeLabels
{
    public static string Of(GameMode mode) => mode switch
    {
        GameMode.Yildirim => "Yıldırım",
        GameMode.Miras => "Miras",
        _ => "Klasik"
    };

    public static string Description(GameMode mode) => mode switch
    {
        GameMode.Yildirim =>
            "Herkes eşit sayıda oynar; tur sayısı dolunca tüm varlıklar oyundaki satış değeriyle " +
            "(%75 mülk, %50 ev/konak) tasfiye edilir ve en yüksek net servet kazanır.",
        GameMode.Miras =>
            "Hedef net servete ulaşan olsa bile oyun tur sonuna kadar sürer. Mülkler %80, ev/konaklar " +
            "inşa bedelinin %125'i değerinde sayılır; tur sonunda hedefi geçenler arasında en yüksek net servet " +
            "otomatik kazanan ilan edilir (eşitlikte ortak kazanan) ve oturum anılara kaydedilir.",
        _ => "Süre veya servet hedefi yok. Klasik Monopoly kurallarıyla bankacı bitirene kadar oynanır."
    };

    public static string Summary(GameState state) => state.Mode switch
    {
        GameMode.Yildirim => $"Yıldırım · {state.TargetRounds} tur",
        GameMode.Miras => $"Miras · Hedef {state.TargetWealth:N0} TL",
        _ => "Klasik"
    };
}
