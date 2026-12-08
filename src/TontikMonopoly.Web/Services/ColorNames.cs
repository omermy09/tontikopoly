using TontikMonopoly.Core.Models;

namespace TontikMonopoly.Web.Services;

public static class ColorNames
{
    public static string Of(PropertyColor color) => color switch
    {
        PropertyColor.Kahverengi => "Kahverengi",
        PropertyColor.AcikMavi => "Açık Mavi",
        PropertyColor.Pembe => "Pembe",
        PropertyColor.Turuncu => "Turuncu",
        PropertyColor.Kirmizi => "Kırmızı",
        PropertyColor.Sari => "Sarı",
        PropertyColor.Yesil => "Yeşil",
        PropertyColor.Lacivert => "Lacivert",
        PropertyColor.UgrakNoktasi => "Uğrak Noktası",
        PropertyColor.KamuHizmetti => "Kamu Hizmeti",
        _ => color.ToString()
    };
}
