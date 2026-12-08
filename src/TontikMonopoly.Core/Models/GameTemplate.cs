using TontikMonopoly.Core.Data;

namespace TontikMonopoly.Core.Models;

/// <summary>
/// Herkesin kendi Tontikopoly'sini kurması için özelleştirilebilir tahta şablonu.
/// Yapısal üyelikler (kare türü, renk grubu, kart eylemi) GameData'dan korunur;
/// adlar, renk görselleri, fiyatlar, kiralar, çarpanlar ve kart metinleri/tutarları özelleştirilebilir.
/// Hem IndexedDB şablon kaydı hem tek başına JSON şablon dosyası olarak kullanılır.
/// </summary>
public class GameTemplate
{
    public string Type { get; set; } = GameData.TemplateArchiveType;
    public string Name { get; set; } = GameData.DefaultBoardName;
    public GameSettings Settings { get; set; } = new();
    public List<Property> Properties { get; set; } = new();
    public List<Card> NasipCards { get; set; } = new();
    public List<Card> KamuFonuCards { get; set; } = new();
}
