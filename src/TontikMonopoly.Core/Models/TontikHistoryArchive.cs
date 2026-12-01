namespace TontikMonopoly.Core.Models;

/// <summary>
/// "Tüm anıları dışa aktar" dosyası. Geçmiş kayıtları tek tek SessionMemory olarak
/// da dışa aktarılabilir; içe aktarmada üç biçim de (bu arşiv, SessionMemory listesi,
/// tek SessionMemory) kabul edilir.
/// </summary>
public class TontikHistoryArchive
{
    public string Type { get; set; } = "TontikopolyGecmisi";
    public List<SessionMemory> Memories { get; set; } = new();
}
