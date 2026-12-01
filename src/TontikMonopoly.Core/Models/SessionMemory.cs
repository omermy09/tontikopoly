namespace TontikMonopoly.Core.Models;

public class SessionMemory
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    /// <summary>
    /// Bitiş anı. Bilerek varsayılanı boş: bir JSON'da bu alan yoksa kayıt anı değildir
    /// (ör. cari oturum yedeği), ve içe aktarma bunu "geçersiz" sayar.
    /// Gerçek anıyı yalnızca GameEngine.EndSession üretir ve tarihi o zaman yazar.
    /// </summary>
    public DateTime EndedAt { get; set; }
    public int? WinnerId { get; set; }
    public string WinnerName { get; set; } = "";
    public GameState State { get; set; } = new();
    public Dictionary<int, string> Photos { get; set; } = new();
}
