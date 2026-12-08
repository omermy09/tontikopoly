namespace TontikMonopoly.Core.Models;

public enum PropertyColor
{
    Kahverengi,
    AcikMavi,
    Pembe,
    Turuncu,
    Kirmizi,
    Sari,
    Yesil,
    Lacivert,
    UgrakNoktasi,
    KamuHizmetti
}

public enum PropertyType
{
    Arsa,
    UgrakNoktasi,
    KamuHizmetti,
    OzelKare
}

public enum GameMode
{
    Klasik,
    Yildirim,
    Miras
}

public enum CardType
{
    Nasip,
    KamuFonu
}

public enum CardActionType
{
    GoToStart,
    GoToProperty,
    GoToNearestUgrakNoktasi,
    GoToNearestKamuHizmeti,
    ReceiveMoney,
    PayMoney,
    PayPerHouse,
    PayEachPlayer,
    ReceiveFromEach,
    GoToKodes,
    GoBack3Spaces,
    KodesExitCard
}

public enum GameActionType
{
    SessionStart,
    SessionEnd,
    PlayerAdded,
    PlayerRenamed,
    MoneyTransfer,
    BankTransaction,
    PropertyAssign,
    PropertyRelease,
    RentPayment,
    HousePurchase,
    HouseSale,
    Mortgage,
    Unmortgage,
    KamuFonuSale,
    CardDrawn,
    CardApplied,
    KodesEntry,
    KodesExit,
    KodesFine,
    Bankruptcy,
    Undo,
    PassStart,
    OvertimeStarted,
    ModeFinished,
    TemplateChanged
}

public enum RentModifier
{
    Normal,
    NasipUgrakNoktasi,
    NasipKamuHizmeti
}

/// <summary>
/// Kartın uygulamada ne ürettiği. TableOnly kartların sonucu masada oynanır,
/// uygulamada yalnızca bilgi olarak gösterilir.
/// </summary>
public enum CardEffect
{
    Money,
    Kodes,
    ExitCard,
    TableOnly
}
