namespace TontikMonopoly.Core.Models;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Balance { get; set; }
    public bool IsInKodes { get; set; }

    /// <summary>Oyuncunun elindeki Kodes çıkış kartı sayısı. Resmî kuralda birden fazla tutulabilir.</summary>
    public int KodesExitCardCount { get; set; }

    /// <summary>
    /// Eski kayıtlarla uyumluluk: state-v3 ve anı JSON'ları yalnızca bu bool'u taşır; okununca
    /// true → 1 karta çevrilir, yazarken sayaçtan türetilir. Çoklu kart için tek doğruluk kaynağı
    /// <see cref="KodesExitCardCount"/>'tur (alıcı tarafta sayı bozulmaz).
    /// </summary>
    public bool HasKodesExitCard
    {
        get => KodesExitCardCount > 0;
        set { if (value && KodesExitCardCount == 0) KodesExitCardCount = 1; }
    }

    public bool IsBankrupt { get; set; }
    public List<int> OwnedPropertyIds { get; set; } = new();

    public bool OwnsProperty(int propertyId) => OwnedPropertyIds.Contains(propertyId);

    public void AddProperty(int propertyId)
    {
        if (!OwnedPropertyIds.Contains(propertyId))
            OwnedPropertyIds.Add(propertyId);
    }

    public void RemoveProperty(int propertyId) => OwnedPropertyIds.Remove(propertyId);
}
