namespace TontikMonopoly.Core.Models;

/// <summary>
/// Bankacının "Uygula"ya basmadan önce kartın sonucunu görmesi için önizleme.
/// Para değerleri oyuncuya göre net etkidir: ödeme eksi, kazanç artı.
/// </summary>
public sealed record CardPreview(
    CardEffect Effect,
    int Amount,
    string Explanation,
    bool RequiresTableMove = false,
    RentModifier? RentModifierHint = null)
{
    /// <summary>Sonuç uygulamada mı işlenir (para, Kodes, çıkış kartı)?</summary>
    public bool AppliesInApp => Effect != CardEffect.TableOnly;
}
