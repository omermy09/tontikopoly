namespace TontikMonopoly.Core.Models;

/// <summary>
/// Oyuncunun tasfiye dökümü: Net Servet = Nakit + Mülk + Ev/Konak − İpotek kaldırma bedeli.
/// Oranlar kayda gömülür; kural ileride değişse de eski anının dökümü doğru görünür.
/// </summary>
public sealed record WealthBreakdown(
    int PlayerId,
    string PlayerName,
    int Balance,
    int PropertyValue,
    int StructureValue,
    int MortgageCost,
    int PropertyValuePercent,
    int StructureValuePercent,
    List<string> OwnedPropertyLabels)
{
    public int NetWealth => Balance + PropertyValue + StructureValue - MortgageCost;

    public int OwnedPropertyCount => OwnedPropertyLabels?.Count ?? 0;
}

/// <summary>
/// Tahtadaki canlı Servet Tablosu satırı. Miras'ta hedef kontrolü ve kazanan seçimiyle birebir aynı
/// net servet dökümünü taşır (mülk %80 + ev/konak %125 − ipotek kaldırma); Klasik ve Yıldırım'da
/// Toplam = Nakit + sahip olunan mülklerin tam tapu fiyatı (<see cref="Property.Price"/>) olur.
/// </summary>
public sealed record BoardWealthEntry(
    int PlayerId,
    string PlayerName,
    int Balance,
    int PropertyValue,
    int PropertyCount,
    int StructureValue = 0,
    int MortgageCost = 0,
    bool UsesNetWealth = false,
    int PropertyValuePercent = 100,
    int StructureValuePercent = 0)
{
    public int Total => Balance + PropertyValue + StructureValue - MortgageCost;
}
