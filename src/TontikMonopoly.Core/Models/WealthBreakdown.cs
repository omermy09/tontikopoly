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
/// Tahtadaki canlı Servet Tablosu satırı: Toplam = Nakit + sahip olunan mülklerin tapu fiyatı
/// (<see cref="Property.Price"/>). Yıldırım/Miras tasfiye oranlarından, ev/konaktan ve ipotek
/// kaldırma bedelinden bağımsızdır; mod sonu puanlamasını değiştirmez.
/// </summary>
public sealed record BoardWealthEntry(
    int PlayerId,
    string PlayerName,
    int Balance,
    int PropertyValue,
    int PropertyCount)
{
    public int Total => Balance + PropertyValue;
}
