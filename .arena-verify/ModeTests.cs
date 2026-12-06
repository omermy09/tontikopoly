using TontikMonopoly.Core.Data;
using TontikMonopoly.Core.Models;
using TontikMonopoly.Core.Services;

int passed = 0, failed = 0;

void Check(bool condition, string name)
{
    if (condition)
    {
        passed++;
        Console.WriteLine($"PASS: {name}");
    }
    else
    {
        failed++;
        Console.WriteLine($"FAIL: {name}");
    }
}

GameEngine NewEngine(GameMode mode, int rounds = 15, int wealth = 3000, int players = 3)
{
    var engine = new GameEngine(new Random(42));
    engine.SetModeOptions(mode, rounds, wealth);
    string[] names = { "Bankaci", "Ayse", "Mehmet", "Zeynep", "Can", "Ece" };
    for (int i = 0; i < players; i++)
        engine.AddPlayer(names[i]);
    engine.StartSession();
    return engine;
}

int Bal(GameEngine e, int id) => e.GetPlayer(id)!.Balance;

// 1. Klasik mod + eski JSON uyumluluğu
var klasik = NewEngine(GameMode.Klasik);
Check(!klasik.Rules.TracksRounds, "Klasik mod tur takip etmez");
Check(klasik.PassStart(1).Success && Bal(klasik, 1) == 1700 && klasik.State.CurrentRound == 1, "Klasik geçiş +200 verir, tur değişmez");
Check(!klasik.CanUndoRoundAdvance, "Klasik geçiş tur geri alma kısayolu açmaz");

var legacy = GameSerializer.FromJson("{\"players\":[{\"id\":1,\"name\":\"Eski\",\"balance\":1200}],\"isSessionStarted\":true}");
Check(legacy is not null && legacy.Mode == GameMode.Klasik && legacy.CurrentRound == 1, "Eski v3 JSON Klasik olarak açılır");
var legacyEngine = new GameEngine();
legacyEngine.LoadState(legacy!);
Check(legacyEngine.State.Properties.Count == 40, "Eski JSON yüklenince 40 kare tamamlanır");

// 2. Mod sınırları ve oturum içi kilit
var setup = new GameEngine();
setup.SetModeOptions(GameMode.Yildirim, 1, 100);
Check(setup.State.TargetRounds == GameData.YildirimMinRounds && setup.State.TargetWealth == GameData.MirasMinTargetWealth, "Alt sınırlar uygulanır");
setup.SetModeOptions(GameMode.Miras, 500, 999999);
Check(setup.State.TargetRounds == GameData.YildirimMaxRounds && setup.State.TargetWealth == GameData.MirasMaxTargetWealth, "Üst sınırlar uygulanır");
setup.SetModeOptions(GameMode.Yildirim, 15, 3000);
setup.AddPlayer("A");
setup.AddPlayer("B");
setup.StartSession();
Check(!setup.SetModeOptions(GameMode.Miras, 10, 5000).Success, "Oturum sürerken mod değiştirilemez");

// 3. Yıldırım: 15 tur, bankacı geçişi, geri alma, bitiş kilidi ve kalıcılık
var y = NewEngine(GameMode.Yildirim, 15, 3000, 3);
Check(y.State.CurrentRound == 1 && y.BankerPlayerId == 1 && !y.IsFinalRound, "Yıldırım 1/15 ile başlar");
y.PassStart(2);
Check(Bal(y, 2) == 1700 && y.State.CurrentRound == 1, "Bankacı dışındaki geçiş turu ilerletmez");
y.UndoLast();
y.PassStart(1);
Check(Bal(y, 1) == 1700 && y.State.CurrentRound == 2 && y.CanUndoRoundAdvance, "Bankacı geçişi turu 2 yapar");
y.UndoLast();
Check(Bal(y, 1) == 1500 && y.State.CurrentRound == 1 && !y.CanUndoRoundAdvance, "Geçiş geri alınınca hem para hem tur geri döner");

for (int i = 0; i < 14; i++) y.PassStart(1);
Check(y.State.CurrentRound == 15 && y.IsFinalRound && !y.IsFinishPending, "14. geçişte son tur (15/15) uyarısı açılır");
y.PassStart(1);
Check(Bal(y, 1) == 4500 && y.IsFinishPending, "15. geçişte bitiş dökümü açılır");
Check(y.State.PendingFinish!.CompletedRound == 15 && y.State.PendingFinish.WinnerIds.SequenceEqual(new[] { 1 }), "En zengin kazanan olarak hesaplanır");
Check(!y.BankTransaction(2, 50, "kilit").Success, "Bitiş beklerken bakiye işlemi kilitli");
Check(y.DrawCard(CardType.Nasip) is null, "Bitiş beklerken kart çekimi kilitli");
Check(!y.PassStart(2).Success, "Bitiş beklerken yeni geçiş kilitli");

var restored = new GameEngine();
restored.LoadState(GameSerializer.FromJson(GameSerializer.ToJson(y.State))!);
Check(restored.IsFinishPending && restored.State.PendingFinish!.Standings.Count == 3 && restored.State.PendingFinish.WinnerIds[0] == 1,
    "Sayfa yenileme/JSON sonrası bekleyen tasfiye korunur");
y.UndoLast();
Check(!y.IsFinishPending && y.State.CurrentRound == 15 && Bal(y, 1) == 4300, "Son turdaki yanlış geçiş geri alınabilir");

// 4. Yıldırım tasfiye matematiği (%75 mülk, %50 ev, ipotek kaldırma düşümü)
var l = NewEngine(GameMode.Yildirim, 2, 3000, 2);
l.AssignProperty(6, 1);   // Barla 100, ev 50
l.AssignProperty(8, 1);   // Seyda 100
l.AssignProperty(9, 1);   // Yahya Kemal 120
l.AssignProperty(5, 1);   // Cep İstasyonu 200
l.AssignProperty(16, 1);  // Adnan Menderes 180
Check(l.BuildHouse(6).Success, "Tam sette ev kurulur");
Check(!l.MortgageProperty(9).Success, "Sette ev varken set mülkü ipotek edilemez");
Check(l.MortgageProperty(16).Success, "Bağımsız mülk ipotek edilir (+90 TL)");
l.PassStart(1);
l.PassStart(1);
var w1 = l.State.PendingFinish!.Standings.First(s => s.PlayerId == 1);
// Bakiye: 1500 - 50 (ev) + 90 (ipotek) + 400 (2 geçiş) = 1940
// Mülk %75: 75 + 75 + 90 + 150 + 135 = 525; Yapı %50: 25; İpotek kaldırma: 99
Check(w1.Balance == 1940 && w1.PropertyValue == 525 && w1.StructureValue == 25 && w1.MortgageCost == 99 && w1.NetWealth == 2391,
    $"Yıldırım servet dökümü doğru (NetWealth={w1.NetWealth})");
var mem = l.LiquidateAndEndSession();
Check(mem is not null && mem.State.Players[0].Balance == 2391 && mem.WinnerId == 1, "Tasfiye sonrası bakiye net servet olur");
Check(l.State.Properties.All(p => p.OwnerId is null && p.Houses == 0 && !p.IsMortgaged), "Tasfiyede tüm mülkler Kamu Fonu'na döner");
Check(mem!.FinalWealth![0].OwnedPropertyCount == 5 &&
      mem.FinalWealth[0].OwnedPropertyLabels.Any(s => s.Contains("Barla") && s.Contains("1 ev")) &&
      mem.FinalWealth[0].OwnedPropertyLabels.Any(s => s.Contains("Adnan Menderes") && s.Contains("ipotekli")),
      "Anı kaydında tasfiye öncesi mülk özeti korunur");

// 5. Eşitlik -> Devam / Beraberlikle Bitir / Uzatmayı geri al
var tie = NewEngine(GameMode.Yildirim, 2, 3000, 2);
tie.PassStart(1);
tie.BankTransaction(2, 400, "denge");
tie.PassStart(1);
Check(tie.IsFinishPending && tie.State.PendingFinish!.IsTie && tie.State.PendingFinish.WinnerIds.Count == 2, "Son turda net servet eşitliği yakalanır");
tie.ContinueAfterTie();
Check(!tie.IsFinishPending && tie.State.IsOvertime && tie.State.CurrentRound == 3, "Devam seçilince uzatma turu açılır");
tie.UndoLast();
Check(tie.IsFinishPending && tie.State.PendingFinish!.IsTie, "Uzatma kararı da geri alınabilir");
tie.ContinueAfterTie();
tie.BankTransaction(2, 50, "fark");
tie.PassStart(1);
Check(tie.IsFinishPending && !tie.State.PendingFinish!.IsTie && tie.State.PendingFinish.WinnerIds[0] == 1, "Uzatma turu sonunda tek lider kazanır");

var tieDraw = NewEngine(GameMode.Yildirim, 2, 3000, 2);
tieDraw.PassStart(1);
tieDraw.BankTransaction(2, 400, "denge");
tieDraw.PassStart(1);
var drawMem = tieDraw.LiquidateAndEndSession();
Check(drawMem is not null && drawMem.WinnerId is null && drawMem.EffectiveWinnerIds.Count == 2 && drawMem.WinnerName.Contains("Beraberlik"),
    "Beraberlikle bitirme ortak kazanan olarak anıya yazılır");

// 6. Miras: %80 mülk, %125 ev/konak, %50 oyun içi ev iadesi, tur sonu kuralı
var m = NewEngine(GameMode.Miras, 15, 3000, 3);
m.AssignProperty(1, 2);
m.AssignProperty(3, 2);
int beforeHouse = m.GetWealth(2).NetWealth; // 1500 + 48 + 48 = 1596
Check(beforeHouse == 1596, $"Miras mülk değeri %80 ({beforeHouse})");
Check(m.BuildHouse(1).Success, "Miras'ta ev kurulur");
int afterHouse = m.GetWealth(2).NetWealth; // 1450 + 96 + 63 = 1609
Check(afterHouse == 1609 && afterHouse > beforeHouse, "Miras'ta 50 TL'lik ev %125 (63 TL) sayılır ve serveti artırır");
Check(m.SellHouse(1).Success && Bal(m, 2) == 1475, "Oyun içi ev satış iadesi %50 kalır (sonsuz kur-sat yok)");
Check(m.GetKamuFonuSaleValue(m.GetProperty(39)!) == 320, "Miras'ta Kamu Fonu satış değeri %80 (400 -> 320)");
m.AssignProperty(39, 1);
m.SellPropertyToKamuFonu(39);
Check(Bal(m, 1) == 1820, "Miras'ta Kamu Fonu'na satış bakiyeye %80 yansır");

// Konak (5 kademe) değeri: 200 TL ev maliyetli lacivert sette 5 * 250 = 1250
m.AssignProperty(37, 2);
m.AssignProperty(39, 2);
for (int i = 0; i < 5; i++) m.BuildHouse(37, true);
var konakWealth = m.GetWealth(2);
Check(konakWealth.StructureValue == 1250, $"Miras konak değeri 5 kademe x %125 ({konakWealth.StructureValue})");

var m2 = NewEngine(GameMode.Miras, 15, 3000, 3);
m2.BankTransaction(2, 1600, "hedef"); // Ayse 3100
Check(!m2.IsFinishPending && m2.State.CurrentRound == 1, "Hedef aşılınca oyun hemen bitmez");
m2.PassStart(2); // Ayse 3300, tur bitmez
Check(!m2.IsFinishPending && m2.State.CurrentRound == 1, "Bankacı dışındaki geçiş turu bitirmez");
m2.PassStart(1); // Bankaci 1700 -> tur sonu
Check(m2.IsFinishPending && m2.State.PendingFinish!.WinnerIds.SequenceEqual(new[] { 2 }), "Tur sonunda hedefi geçen kazanır");

var m3 = NewEngine(GameMode.Miras, 15, 3000, 2);
m3.BankTransaction(2, 1600, "hedef"); // Ayse 3100
m3.TransferMoney(2, 1, 300);          // Ayse 2800 (<3000), Bankaci 1800
m3.PassStart(1);                      // Bankaci 2000, kimse >=3000 değil
Check(!m3.IsFinishPending && m3.State.CurrentRound == 2, "Tur sonunda hedefin altına düşüldüyse oyun sürer");

// İki oyuncu da hedefi geçerse tur sonunda daha yüksek net servet kazanır
var m4 = NewEngine(GameMode.Miras, 15, 3000, 2);
m4.BankTransaction(1, 1500, "hedef1"); // Bankaci 3000
m4.BankTransaction(2, 1400, "hedef2"); // Ayse 2900
m4.PassStart(2);                       // Ayse 3100 (tur bitmez)
m4.PassStart(1);                       // Bankaci 3200, Ayse 3100
Check(m4.IsFinishPending && !m4.State.PendingFinish!.IsTie && m4.State.PendingFinish!.WinnerIds.SequenceEqual(new[] { 1 }),
    "Miras tur sonunda daha yüksek net servet kazanır");

// Miras uzatmada artık hedef şartı aranmaz, tek lider kazanır

var m5 = NewEngine(GameMode.Miras, 15, 3000, 2);
m5.BankTransaction(1, 1300, "esit"); // 2800
m5.BankTransaction(2, 1700, "esit"); // 3200
m5.PassStart(1);                     // Bankaci 3000, Ayse 3200 -> değil; eşitlemek için:
m5.UndoLast();
m5.BankTransaction(2, -200, "duzelt"); // Bankaci 2800, Ayse 3000
m5.PassStart(1);                     // Bankaci 3000, Ayse 3000 -> eşit!
Check(m5.IsFinishPending && m5.State.PendingFinish!.IsTie, "Miras tur sonunda tepede eşitlik yakalanır");
m5.ContinueAfterTie();
m5.TransferMoney(1, 2, 600); // Bankaci 2400, Ayse 3600 -> ikisini de hedef altına çekelim:
m5.TransferMoney(2, 1, 900); // Bankaci 3300, Ayse 2700
m5.BankTransaction(1, -500, "dusur"); // Bankaci 2800, Ayse 2700 (ikisi de <3000)
m5.PassStart(1); // Bankaci 3000 -> hedefi geçti; hedef altı durumu için farklı kontrol:
Check(m5.IsFinishPending && m5.State.PendingFinish!.WinnerIds.SequenceEqual(new[] { 1 }), "Miras uzatma turu sonunda lider belirlenir");

// Manuel erken bitişte tasfiye yapılmaz; anıda tasfiye dökümü yerine canlı mülk özeti kalır
var manual = NewEngine(GameMode.Miras, 15, 3000, 2);
manual.AssignProperty(39, 2);
var manualMem = manual.EndSession(2);
Check(manualMem.FinalWealth is null && manualMem.State.Properties.Any(p => p.OwnerId == 2),
    "Manuel bitişte tasfiye dökümü eklenmez, mülk sahipliği korunur");

// 7. GoToStart kartı bankacıya turu ilerletir
var g = NewEngine(GameMode.Yildirim, 15, 3000, 2);
var goStart = GameData.NasipCards.First(c => c.ActionType == CardActionType.GoToStart);
g.ApplyCard(goStart, 2);
Check(Bal(g, 2) == 1700 && g.State.CurrentRound == 1, "GoToStart kartı diğer oyuncuda turu ilerletmez");
g.ApplyCard(goStart, 1);
Check(Bal(g, 1) == 1700 && g.State.CurrentRound == 2 && g.CanUndoRoundAdvance, "GoToStart kartı bankacıda turu ilerletir");
g.UndoLast();
Check(Bal(g, 1) == 1500 && g.State.CurrentRound == 1, "GoToStart geri alınınca tur da geri döner");

Console.WriteLine($"\nSONUÇ: {passed} geçti, {failed} başarısız");
return failed == 0 ? 0 : 1;
