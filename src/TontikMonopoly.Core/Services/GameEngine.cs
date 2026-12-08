using TontikMonopoly.Core.Data;
using TontikMonopoly.Core.Models;

namespace TontikMonopoly.Core.Services;

public class GameEngine
{
    /// <summary>Geri alınabilecek en fazla işlem sayısı (ürün kararı: son 2 işlem).</summary>
    public const int MaxUndoSteps = 2;

    private readonly Random _random;
    private readonly List<UndoSnapshot> _undoStack = new();
    private int _logEntryIdCounter = 1;

    public GameState State { get; private set; }
    public event Action? StateChanged;

    /// <summary>Geri alınan işlemin açıklaması. Bekleyen kart panelinin geri gelmesi için kullanılır.</summary>
    public event Action<string>? Undone;

    public GameEngine(Random? random = null)
    {
        _random = random ?? Random.Shared;
        State = CreateNewState();
    }

    public bool HasPlayers => State.Players.Count > 0;
    public int UndoCount => _undoStack.Count;

    /// <summary>En son geri alınabilir işlemin açıklaması (kart uygulamasıyla eşleştirmek için).</summary>
    public string? LastUndoDescription { get; private set; }

    /// <summary>Oyuncularda şu anda toplam kaç Kodes çıkış kartı var.</summary>
    public int KodesExitCardsHeld => State.Players.Sum(p => p.KodesExitCardCount);

    /// <summary>Masada dağıtılacak çıkış kartı kaldı mı (toplam kart sayısı GameData'da).</summary>
    public bool CanGrantKodesExitCard => KodesExitCardsHeld < GameData.KodesExitCardTotal;

    public ModeRuleSet Rules => ModeRules.For(State.Mode);

    public int StartMoney => State.Settings.StartMoney;
    public int PassStartBonus => State.Settings.PassStartBonus;
    public int KodesFine => State.Settings.KodesFine;
    public int MirasMinTargetWealth => Math.Max(GameData.MirasMinTargetWealth, StartMoney + 100);
    public bool IsTemplateCustomized => TemplateRules.IsCustomized(CaptureTemplate());

    /// <summary>Ana kart seti: özelleştirilmişse oturumdaki set, değilse GameData varsayılanı.</summary>
    public IReadOnlyList<Card> GetCardSet(CardType type) => type switch
    {
        CardType.Nasip when State.NasipCardSet is { Count: > 0 } => State.NasipCardSet,
        CardType.KamuFonu when State.KamuFonuCardSet is { Count: > 0 } => State.KamuFonuCardSet,
        CardType.Nasip => GameData.NasipCards,
        _ => GameData.KamuFonuCards
    };

    /// <summary>Tur sonunda bitiş kararı bekleniyor; tasfiye/uzatma veya geri alma dışında işlem kilitlidir.</summary>
    public bool IsFinishPending => State.PendingFinish is not null;

    public bool IsFinalRound =>
        Rules.HasRoundLimit && !State.IsOvertime && State.CurrentRound >= State.TargetRounds;

    public int BankerPlayerId =>
        State.FirstPlayerId != 0 ? State.FirstPlayerId : State.Players.FirstOrDefault()?.Id ?? 0;

    /// <summary>Son geri alınabilir işlem turu ilerleten bir geçiş mi (yanlış basılan turu tek dokunuşla geri almak için).</summary>
    public bool CanUndoRoundAdvance => _undoStack.Count > 0 && _undoStack[^1].AdvancesRound;

    private const string FinishPendingMessage = "Tur tamamlandı; önce tasfiye/uzatma kararı verin veya son geçişi geri alın.";

    /// <summary>Geri alınabilir işlemler; en sondaki işlem ilk sıradadır.</summary>
    public IReadOnlyList<string> UndoDescriptions =>
        _undoStack.AsEnumerable().Reverse().Select(u => u.Description).ToList();

    private sealed record UndoSnapshot(string Description, string StateJson, bool AdvancesRound = false);

    #region Oturum

    public void LoadState(GameState state)
    {
        State = state;
        State.Players ??= new List<Player>();
        State.Properties ??= new List<Property>();
        State.NasipDeck ??= new List<Card>();
        State.KamuFonuDeck ??= new List<Card>();
        State.GameLog ??= new List<GameLogEntry>();
        State.Settings ??= new GameSettings();
        State.Settings.Normalize();
        State.BoardName = TemplateRules.CleanText(State.BoardName, GameData.DefaultBoardName, GameData.MaxBoardNameLength);

        if (State.Properties.Count != GameData.BoardSize)
        {
            State.Properties = GameData.BoardProperties.Select(CloneProperty).ToList();
        }
        else
        {
            // Özel ad/fiyat/kira değerlerini koru; yalnızca bozuk alanları ve yapısal kimlikleri onar.
            var sanitized = TemplateRules.Normalize(new GameTemplate
            {
                Name = State.BoardName,
                Settings = State.Settings,
                Properties = State.Properties
            }).Properties.ToDictionary(p => p.Id);
            var runtimeById = State.Properties.GroupBy(p => p.Id).ToDictionary(g => g.Key, g => g.Last());

            State.Properties = GameData.BoardProperties.Select(def =>
            {
                var clean = sanitized[def.Id];
                if (runtimeById.TryGetValue(def.Id, out var runtime))
                {
                    clean.OwnerId = runtime.OwnerId;
                    clean.Houses = Math.Clamp(runtime.Houses, 0, GameData.MaxBuildingLevel);
                    clean.IsMortgaged = runtime.IsMortgaged;
                }
                return clean;
            }).ToList();
        }

        if (State.NasipCardSet is { Count: > 0 })
            State.NasipCardSet = TemplateRules.Normalize(new GameTemplate { NasipCards = State.NasipCardSet }).NasipCards;
        if (State.KamuFonuCardSet is { Count: > 0 })
            State.KamuFonuCardSet = TemplateRules.Normalize(new GameTemplate { KamuFonuCards = State.KamuFonuCardSet }).KamuFonuCards;

        State.NasipDeck = SyncDeckWithSet(State.NasipDeck, GetCardSet(CardType.Nasip));
        State.KamuFonuDeck = SyncDeckWithSet(State.KamuFonuDeck, GetCardSet(CardType.KamuFonu));

        if (State.NasipDeck.Count == 0)
            State.NasipDeck = CreateShuffledDeck(GetCardSet(CardType.Nasip));
        if (State.KamuFonuDeck.Count == 0)
            State.KamuFonuDeck = CreateShuffledDeck(GetCardSet(CardType.KamuFonu));

        if (State.CurrentRound < 1)
            State.CurrentRound = 1;
        if (State.TargetRounds < GameData.YildirimMinRounds)
            State.TargetRounds = GameData.YildirimDefaultRounds;
        if (State.TargetWealth < MirasMinTargetWealth || State.TargetWealth > GameData.MirasMaxTargetWealth)
            State.TargetWealth = Math.Clamp(GameData.MirasDefaultTargetWealth, MirasMinTargetWealth, GameData.MirasMaxTargetWealth);

        // Bu özellikten önce kaydedilmiş Miras tur-sonu bekleyişleri de otomatik bitişe yükselir.
        if (Rules.HasWealthTarget && State.PendingFinish is { } mirasFinish)
            mirasFinish.AutoFinish = true;

        RebuildOwnedProperties();
        RecalculateLogCounter();
        _undoStack.Clear();
        NotifyStateChanged();
    }

    public OperationResult SetModeOptions(GameMode mode, int targetRounds, int targetWealth)
    {
        if (State.IsSessionStarted)
            return OperationResult.Fail("Oturum sürerken oyun modu değiştirilemez.");

        if (!Enum.IsDefined(mode))
            mode = GameMode.Klasik;

        State.Mode = mode;
        State.TargetRounds = Math.Clamp(targetRounds, GameData.YildirimMinRounds, GameData.YildirimMaxRounds);
        State.TargetWealth = Math.Clamp(targetWealth, MirasMinTargetWealth, GameData.MirasMaxTargetWealth);
        NotifyStateChanged();
        return OperationResult.Ok();
    }

    public Player? AddPlayer(string name)
    {
        if (State.IsSessionStarted || State.Players.Count >= GameData.MaxPlayers || string.IsNullOrWhiteSpace(name))
            return null;

        var player = new Player
        {
            Id = State.Players.Count == 0 ? 1 : State.Players.Max(p => p.Id) + 1,
            Name = name.Trim(),
            Balance = StartMoney
        };

        State.Players.Add(player);
        AddLog(GameActionType.PlayerAdded, player.Id,
            $"Oyuncu '{player.Name}' eklendi. Başlangıç bakiyesi: {StartMoney:N0} TL", -1, StartMoney);
        NotifyStateChanged();
        return player;
    }

    public OperationResult RemovePlayer(int playerId)
    {
        if (State.IsSessionStarted)
            return OperationResult.Fail("Oturum sürerken oyuncu çıkarılamaz.");

        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");

        State.Players.Remove(player);
        NotifyStateChanged();
        return OperationResult.Ok($"{player.Name} çıkarıldı.");
    }

    public OperationResult RenamePlayer(int playerId, string name)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (FinishLock() is { } renameLock)
            return renameLock;
        if (string.IsNullOrWhiteSpace(name))
            return OperationResult.Fail("İsim boş olamaz.");

        string oldName = player.Name;
        string newName = name.Trim();
        if (oldName == newName)
            return OperationResult.Ok();

        player.Name = newName;
        AddLog(GameActionType.PlayerRenamed, playerId, $"Oyuncu adı '{oldName}' → '{newName}' olarak güncellendi.");
        NotifyStateChanged();
        return OperationResult.Ok($"{oldName} → {newName}");
    }

    public bool StartSession()
    {
        if (State.Players.Count < GameData.MinPlayers || State.Players.Count > GameData.MaxPlayers)
            return false;

        ResetRuntimeState();
        State.IsSessionStarted = true;
        State.StartedAt = DateTime.Now;
        State.FirstPlayerId = State.Players[0].Id;

        string modeNote = Rules.HasRoundLimit
            ? $"{Rules.Name} ({State.TargetRounds} tur)"
            : Rules.HasWealthTarget
                ? $"{Rules.Name} (hedef {State.TargetWealth:N0} TL net servet)"
                : Rules.Name;

        AddLog(GameActionType.SessionStart, -1,
            $"Oturum başladı. Tahta: {State.BoardName}. Mod: {modeNote}. {State.Players.Count} oyuncu, başlangıç bakiyesi {StartMoney:N0} TL.");
        NotifyStateChanged();
        return true;
    }

    public void PrepareNewSession()
    {
        // Özelleştirilmiş tahta şablonu yeni oturumda da korunur (yalnızca oyun içi durum sıfırlanır).
        var template = CaptureTemplate();
        ApplyTemplateCore(template);
        ResetRuntimeState();
        State.IsSessionStarted = false;
        NotifyStateChanged();
    }

    private void ResetRuntimeState()
    {
        foreach (var player in State.Players)
        {
            player.Balance = StartMoney;
            player.IsInKodes = false;
            player.KodesExitCardCount = 0;
            player.IsBankrupt = false;
            player.OwnedPropertyIds.Clear();
        }

        foreach (var property in State.Properties)
        {
            property.OwnerId = null;
            property.Houses = 0;
            property.IsMortgaged = false;
        }

        State.NasipDeck = CreateShuffledDeck(GetCardSet(CardType.Nasip));
        State.KamuFonuDeck = CreateShuffledDeck(GetCardSet(CardType.KamuFonu));
        State.GameLog.Clear();
        State.CurrentRound = 1;
        State.IsOvertime = false;
        State.PendingFinish = null;
        _logEntryIdCounter = 1;
        _undoStack.Clear();
    }

    public SessionMemory EndSession(int? winnerId)
    {
        var ids = winnerId is int id && GetPlayer(id) is not null ? new List<int> { id } : new List<int>();
        return EndSessionInternal(ids, null, null);
    }

    private string ManualEndAmount(Player player) =>
        Rules.HasWealthTarget
            ? $"{GetWealth(player.Id).NetWealth:N0} TL net servet, {player.Balance:N0} TL nakit"
            : $"{player.Balance:N0} TL";

    private SessionMemory EndSessionInternal(
        List<int> winnerIds,
        List<WealthBreakdown>? finalWealth,
        string? winnerAnnouncement)
    {
        var winners = State.Players.Where(p => winnerIds.Contains(p.Id)).ToList();
        string description;
        string winnerName;
        string Amount(Player player) =>
            finalWealth is null ? ManualEndAmount(player) : $"{player.Balance:N0} TL";

        if (winners.Count == 0)
        {
            description = "Oturum bitirildi. Kazanan seçilmedi.";
            winnerName = "";
        }
        else if (winners.Count == 1)
        {
            winnerName = winners[0].Name;
            description = $"Oturum bitirildi. Kazanan: {winnerName} ({Amount(winners[0])}).";
            if (!string.IsNullOrWhiteSpace(winnerAnnouncement))
                description += $" {winnerAnnouncement}.";
        }
        else
        {
            winnerName = string.Join(" & ", winners.Select(w => w.Name)) + " (Beraberlik)";
            string amounts = string.Join(", ", winners.Select(w => $"{w.Name} ({Amount(w)})"));
            description = $"Oturum berabere bitirildi. Kazananlar: {amounts}.";
            if (!string.IsNullOrWhiteSpace(winnerAnnouncement))
                description += $" {winnerAnnouncement}.";
        }

        AddLog(GameActionType.SessionEnd, winners.Count == 1 ? winners[0].Id : -1, description);
        State.PendingFinish = null;
        NotifyStateChanged();

        return new SessionMemory
        {
            EndedAt = DateTime.Now,
            WinnerId = winners.Count == 1 ? winners[0].Id : null,
            WinnerName = winnerName,
            WinnerIds = winnerIds.ToList(),
            FinalWealth = finalWealth,
            WinnerAnnouncement = winnerAnnouncement,
            State = GameSerializer.Clone(State)
        };
    }

    #endregion

    #region Tahta Şablonu

    public GameTemplate CaptureTemplate() => TemplateRules.FromState(State);

    /// <summary>
    /// Kurulum ekranında tahta şablonunu uygular. Oturum sürerken kilitlidir ki oyun ortasında
    /// tapu/kira değerleri değişmesin. Kurulumdaki oyuncuların bakiyesi yeni başlangıç parasına eşitlenir.
    /// </summary>
    public OperationResult ApplyTemplate(GameTemplate template)
    {
        if (State.IsSessionStarted)
            return OperationResult.Fail("Oturum sürerken tahta şablonu değiştirilemez; önce yeni oturuma dönün.");

        var normalized = TemplateRules.Normalize(template);
        ApplyTemplateCore(normalized);
        _undoStack.Clear();

        AddLog(GameActionType.TemplateChanged, -1,
            $"Tahta şablonu uygulandı: {State.BoardName} (başlangıç {StartMoney:N0} TL, geçiş +{PassStartBonus:N0} TL, Kodes çıkışı {KodesFine:N0} TL).");
        NotifyStateChanged();
        return OperationResult.Ok($"{State.BoardName} şablonu uygulandı.");
    }

    public OperationResult ResetTemplateToDefault() => ApplyTemplate(TemplateRules.CreateDefault());

    private void ApplyTemplateCore(GameTemplate normalized)
    {
        State.BoardName = normalized.Name;
        State.Settings = normalized.Settings;
        State.Properties = normalized.Properties.Select(CloneProperty).ToList();
        State.NasipCardSet = normalized.NasipCards.Select(CloneCard).ToList();
        State.KamuFonuCardSet = normalized.KamuFonuCards.Select(CloneCard).ToList();
        State.NasipDeck = CreateShuffledDeck(State.NasipCardSet);
        State.KamuFonuDeck = CreateShuffledDeck(State.KamuFonuCardSet);

        State.TargetWealth = Math.Clamp(State.TargetWealth, MirasMinTargetWealth, GameData.MirasMaxTargetWealth);

        foreach (var player in State.Players)
        {
            player.Balance = StartMoney;
            player.OwnedPropertyIds.Clear();
        }
    }

    #endregion

    #region Oyun Modu ve Tur

    public WealthBreakdown GetWealth(int playerId)
    {
        var player = GetPlayer(playerId);
        return player is null
            ? new WealthBreakdown(playerId, "", 0, 0, 0, 0, Rules.PropertyValuePercent, Rules.StructureWealthPercent, new List<string>())
            : WealthCalculator.Calculate(player, State.Properties, Rules);
    }

    public List<WealthBreakdown> GetStandings() =>
        State.Players
            .Select(p => WealthCalculator.Calculate(p, State.Properties, Rules))
            .OrderByDescending(w => w.NetWealth)
            .ThenByDescending(w => w.Balance)
            .ThenBy(w => w.PlayerId)
            .ToList();

    public int GetKamuFonuSaleValue(Property property) =>
        WealthCalculator.PercentValue(property.Price, Rules.PropertyValuePercent);

    /// <summary>
    /// Başlangıçtan geçiş (tutar şablondaki PassStartBonus'tan; varsayılan +200 TL). Modlu oyunda bankacının (ilk oyuncunun) geçişi turu
    /// ilerletir; son turda Yıldırım'ı tasfiye onayına, hedef aşıldıysa Miras'ı otomatik kazanan bitişine taşır.
    /// </summary>
    public OperationResult PassStart(int playerId)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (!State.IsSessionStarted)
            return OperationResult.Fail("Oturum başlamadı.");
        if (IsFinishPending)
            return OperationResult.Fail(FinishPendingMessage);

        bool advancesRound = Rules.TracksRounds && player.Id == BankerPlayerId;
        string undoText = $"{player.Name}: Başlangıç geçişi +{PassStartBonus:N0} TL" +
            (advancesRound ? " (tur ilerletme)" : "");
        PushUndo(undoText, advancesRound);

        player.Balance += PassStartBonus;
        string roundNote = advancesRound ? AdvanceRound() : "";

        AddLog(GameActionType.PassStart, playerId,
            $"{player.Name} Başlangıçtan geçti: +{PassStartBonus:N0} TL.{roundNote}",
            -1, PassStartBonus);

        NotifyStateChanged();
        return OperationResult.Ok($"{player.Name} +{PassStartBonus:N0} TL geçiş aldı.{roundNote}");
    }

    public OperationResult ContinueAfterTie()
    {
        if (State.PendingFinish is not { IsTie: true, AutoFinish: false })
            return OperationResult.Fail("Uzatılacak bir eşitlik yok.");

        PushUndo($"Eşitlik: {State.CurrentRound + 1}. tura uzatma");
        State.PendingFinish = null;
        State.IsOvertime = true;
        State.CurrentRound++;

        AddLog(GameActionType.OvertimeStarted, -1,
            $"Tur sonunda net servet eşitliği bozulmadı. Oyun {State.CurrentRound}. tura uzadı; bir sonraki tur sonunda tek lider kazanır.");
        NotifyStateChanged();
        return OperationResult.Ok($"Oyun {State.CurrentRound}. tura uzadı.");
    }

    /// <summary>
    /// Tüm mülkleri modun tasfiye değeriyle Kamu Fonu'na çevirir, bakiyeleri net servet yapar
    /// ve oturumu kazanan(lar)la anı olarak üretir. Tek geri alınabilir işlemdir.
    /// </summary>
    public SessionMemory? LiquidateAndEndSession()
    {
        var finish = State.PendingFinish;
        if (finish is null || finish.WinnerIds.Count == 0)
            return null;

        PushUndo($"{Rules.Name}: tasfiye ve oturum sonu");
        var standings = finish.Standings;

        foreach (var row in standings)
        {
            var player = GetPlayer(row.PlayerId);
            if (player is null)
                continue;

            player.Balance = row.NetWealth;
            player.OwnedPropertyIds.Clear();
            player.IsInKodes = false;
        }

        foreach (var property in State.Properties)
        {
            property.OwnerId = null;
            property.Houses = 0;
            property.IsMortgaged = false;
        }

        foreach (var row in standings)
        {
            AddLog(GameActionType.ModeFinished, row.PlayerId,
                $"{row.PlayerName} tasfiyesi: {row.Balance:N0} nakit + {row.PropertyValue:N0} mülk (%{row.PropertyValuePercent}) " +
                $"+ {row.StructureValue:N0} ev/konak (%{row.StructureValuePercent}) − {row.MortgageCost:N0} ipotek kaldırma = {row.NetWealth:N0} TL.",
                -1, row.NetWealth);
        }

        string winnerText = string.Join(", ", standings
            .Where(s => finish.WinnerIds.Contains(s.PlayerId))
            .Select(s => $"{s.PlayerName} ({s.NetWealth:N0} TL)"));
        string? announcement = finish.AutoFinish ? finish.TargetWinAnnouncement : null;
        string outcome = announcement is not null
            ? $"{announcement}. Net servet: {winnerText}."
            : finish.IsTie ? $"Beraberlik: {winnerText}." : $"Kazanan: {winnerText}.";
        AddLog(GameActionType.ModeFinished, -1, $"{Rules.Name} tamamlandı. {finish.Reason} {outcome}");

        return EndSessionInternal(finish.WinnerIds, standings, announcement);
    }

    /// <summary>Bankacı Başlangıçtan geçti: mevcut tur bitti. Ya yeni turu açar ya bitişi hesaplar.</summary>
    private string AdvanceRound()
    {
        int completed = State.CurrentRound;

        if (Rules.HasRoundLimit && !State.IsOvertime && completed < State.TargetRounds)
        {
            State.CurrentRound++;
            string finalNote = IsFinalRound ? " Son tur!" : "";
            return $" Tur {State.CurrentRound}/{State.TargetRounds} başladı.{finalNote}";
        }

        var standings = GetStandings();
        var eligible = Rules.HasWealthTarget && !State.IsOvertime
            ? standings.Where(s => s.NetWealth >= State.TargetWealth).ToList()
            : standings;

        if (eligible.Count == 0)
        {
            State.CurrentRound++;
            return $" {completed}. tur bitti; hedefe ulaşan yok. Tur {State.CurrentRound} başladı.";
        }

        string reason = Rules.HasRoundLimit && !State.IsOvertime
            ? $"{State.TargetRounds} tur tamamlandı."
            : Rules.HasWealthTarget && !State.IsOvertime
                ? $"{completed}. tur sonunda {State.TargetWealth:N0} TL hedefi aşıldı."
                : $"{completed}. uzatma turu tamamlandı.";

        OpenFinish(reason, completed, standings, eligible);
        var finish = State.PendingFinish!;
        if (finish.AutoFinish)
            return $" {completed}. tur bitti. {finish.TargetWinAnnouncement} ({finish.TopWealth:N0} TL net servet).";

        return finish.IsTie
            ? $" {completed}. tur bitti; tepede eşitlik var."
            : $" {completed}. tur bitti; kazanan belirlendi.";
    }

    private void OpenFinish(string reason, int completedRound, List<WealthBreakdown> standings, List<WealthBreakdown> eligible)
    {
        int topWealth = eligible.Max(s => s.NetWealth);
        State.PendingFinish = new ModeFinishSummary
        {
            Reason = reason,
            CompletedRound = completedRound,
            WinnerIds = eligible.Where(s => s.NetWealth == topWealth).Select(s => s.PlayerId).ToList(),
            Standings = standings,
            AutoFinish = Rules.HasWealthTarget
        };
    }

    #endregion

    #region Para ve Kodes

    public OperationResult BankTransaction(int playerId, int amount, string description)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (FinishLock() is { } bankLock)
            return bankLock;
        if (amount == 0)
            return OperationResult.Fail("Tutar 0 olamaz.");

        string note = string.IsNullOrWhiteSpace(description) ? "Bakiye düzeltmesi" : description.Trim();
        PushUndo($"{player.Name}: {note} ({GameData.SignedTl(amount)})");

        player.Balance += amount;
        AddLog(GameActionType.BankTransaction, playerId,
            $"{player.Name}: {note} ({GameData.SignedTl(amount)})", -1, amount);

        NotifyStateChanged();
        return OperationResult.Ok(BalanceMessage(player));
    }

    public OperationResult TransferMoney(int fromPlayerId, int toPlayerId, int amount, string? note = null)
    {
        var from = GetPlayer(fromPlayerId);
        var to = GetPlayer(toPlayerId);

        if (from is null || to is null)
            return OperationResult.Fail("Oyuncular bulunamadı.");
        if (FinishLock() is { } transferLock)
            return transferLock;
        if (from.Id == to.Id)
            return OperationResult.Fail("Aynı oyuncuya transfer yapılamaz.");
        if (amount <= 0)
            return OperationResult.Fail("Tutar 0'dan büyük olmalı.");

        PushUndo($"{from.Name} → {to.Name}: {amount:N0} TL");
        from.Balance -= amount;
        to.Balance += amount;

        string description = $"{from.Name} → {to.Name}: {amount:N0} TL transfer";
        if (!string.IsNullOrWhiteSpace(note))
            description += $" ({note.Trim()})";
        AddLog(GameActionType.MoneyTransfer, from.Id, description, -1, -amount);

        NotifyStateChanged();
        string warning = from.Balance < 0 ? $" {from.Name} bakiyesi eksiye düştü." : "";
        return OperationResult.Ok($"{description}.{warning}");
    }

    public OperationResult SetKodes(int playerId, bool isInKodes)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (FinishLock() is { } kodesLock)
            return kodesLock;
        if (player.IsInKodes == isInKodes)
            return OperationResult.Fail(isInKodes ? "Oyuncu zaten Kodes'te." : "Oyuncu Kodes'te değil.");

        PushUndo($"{player.Name}: {(isInKodes ? "Kodes'e gönderildi" : "Kodes'ten çıkarıldı")}");
        player.IsInKodes = isInKodes;

        if (isInKodes)
            AddLog(GameActionType.KodesEntry, playerId, $"{player.Name} Kodes'e gönderildi.");
        else
            AddLog(GameActionType.KodesExit, playerId, $"{player.Name} Kodes'ten çıkarıldı.");

        NotifyStateChanged();
        return OperationResult.Ok(isInKodes ? $"{player.Name} Kodes'te." : $"{player.Name} Kodes'ten çıktı.");
    }

    public OperationResult PayKodesFine(int playerId)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (FinishLock() is { } fineLock)
            return fineLock;
        if (!player.IsInKodes)
            return OperationResult.Fail("Oyuncu Kodes'te değil.");

        PushUndo($"{player.Name}: Kodes çıkışı {KodesFine:N0} TL");
        player.Balance -= KodesFine;
        player.IsInKodes = false;
        AddLog(GameActionType.KodesFine, playerId,
            $"{player.Name} {KodesFine:N0} TL ödeyerek Kodes'ten çıktı.", -1, -KodesFine);

        NotifyStateChanged();
        return OperationResult.Ok(BalanceMessage(player));
    }

    public OperationResult GrantKodesExitCard(int playerId)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (FinishLock() is { } grantLock)
            return grantLock;
        if (!CanGrantKodesExitCard)
            return OperationResult.Fail(
                $"Oyuncularda toplam {GameData.KodesExitCardTotal} çıkış kartı var; masada verilecek kart kalmadı.");

        PushUndo($"{player.Name}: Kodes çıkış kartı verildi");
        player.KodesExitCardCount++;
        string countNote = player.KodesExitCardCount > 1
            ? $" ({player.KodesExitCardCount} çıkış kartı var.)"
            : "";
        AddLog(GameActionType.KodesExit, playerId,
            $"{player.Name} Kodes'ten ücretsiz çıkış kartı aldı.{countNote}");

        NotifyStateChanged();
        return OperationResult.Ok($"{player.Name} çıkış kartını aldı.{countNote}");
    }

    public OperationResult UseKodesExitCard(int playerId)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (FinishLock() is { } useCardLock)
            return useCardLock;
        if (player.KodesExitCardCount == 0)
            return OperationResult.Fail("Oyuncunun çıkış kartı yok.");
        if (!player.IsInKodes)
            return OperationResult.Fail("Oyuncu Kodes'te değil; çıkış kartı yalnızca Kodes'ten çıkmak için kullanılır.");

        PushUndo($"{player.Name}: çıkış kartı kullanıldı");
        player.KodesExitCardCount--;
        player.IsInKodes = false;

        string remaining = player.KodesExitCardCount > 0
            ? $" ({player.KodesExitCardCount} çıkış kartı kaldı.)"
            : "";
        AddLog(GameActionType.KodesExit, playerId,
            $"{player.Name} çıkış kartını kullanarak Kodes'ten çıktı.{remaining}");

        NotifyStateChanged();
        return OperationResult.Ok($"{player.Name} çıkış kartını kullanarak Kodes'ten çıktı.{remaining}");
    }

    public OperationResult SetBankrupt(int playerId, bool isBankrupt)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (FinishLock() is { } bankruptLock)
            return bankruptLock;
        if (player.IsBankrupt == isBankrupt)
            return OperationResult.Fail(isBankrupt ? "Oyuncu zaten iflas işaretli." : "Oyuncu iflas işaretli değil.");

        PushUndo($"{player.Name}: iflas işareti {(isBankrupt ? "eklendi" : "kaldırıldı")}");
        player.IsBankrupt = isBankrupt;
        AddLog(GameActionType.Bankruptcy, playerId,
            isBankrupt ? $"{player.Name} iflas işaretlendi. Mülkleri korunuyor." : $"{player.Name} iflas işareti kaldırıldı.");

        NotifyStateChanged();
        return OperationResult.Ok(isBankrupt ? $"{player.Name} iflas işaretlendi." : $"{player.Name} iflas işareti kaldırıldı.");
    }

    #endregion

    #region Emlak

    public OperationResult AssignProperty(int propertyId, int? ownerId, bool chargePrice = false)
    {
        var property = GetProperty(propertyId);
        if (property is null)
            return OperationResult.Fail("Mülk bulunamadı.");
        if (FinishLock() is { } assignLock)
            return assignLock;
        if (property.Type == PropertyType.OzelKare)
            return OperationResult.Fail("Özel kareye sahiplik atanamaz.");

        Player? newOwner = ownerId.HasValue ? GetPlayer(ownerId.Value) : null;
        if (ownerId.HasValue && newOwner is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (newOwner is not null && newOwner.IsBankrupt)
            return OperationResult.Fail("İflas işaretli oyuncuya mülk atanamaz.");
        if (property.OwnerId == ownerId && !chargePrice)
            return OperationResult.Fail("Sahiplik zaten aynı.");

        bool releasing = ownerId is null;
        string action = newOwner is null
            ? $"{property.Name}: sahipsiz yapıldı"
            : $"{property.Name} → {newOwner.Name}" + (chargePrice ? $" ({property.Price:N0} TL düşüldü)" : "");
        PushUndo(action);

        if (property.OwnerId is int oldOwnerId)
            GetPlayer(oldOwnerId)?.RemoveProperty(propertyId);

        if (releasing)
        {
            property.Houses = 0;
            property.IsMortgaged = false;
        }

        if (newOwner is not null)
        {
            if (chargePrice)
                newOwner.Balance -= property.Price;
            newOwner.AddProperty(propertyId);
        }

        property.OwnerId = ownerId;

        if (releasing)
        {
            AddLog(GameActionType.PropertyRelease, -1, $"{property.Name} sahipsiz bırakıldı.");
        }
        else
        {
            string priceNote = chargePrice ? $" Bedel: {property.Price:N0} TL." : "";
            AddLog(GameActionType.PropertyAssign, newOwner!.Id,
                $"{newOwner.Name} '{property.Name}' mülkünü devraldı.{priceNote}", propertyId,
                chargePrice ? -property.Price : 0);
        }

        NotifyStateChanged();
        string message = releasing
            ? $"{property.Name} sahipsiz."
            : $"{property.Name} → {newOwner!.Name}." + (newOwner.Balance < 0 ? " Bakiye eksiye düştü." : "");
        return OperationResult.Ok(message);
    }

    public OperationResult BuildHouse(int propertyId, bool force = false)
    {
        var property = GetProperty(propertyId);
        if (property is null || property.Type != PropertyType.Arsa)
            return OperationResult.Fail("Bu kareye ev/konak kurulamaz.");
        if (FinishLock() is { } buildLock)
            return buildLock;

        var owner = GetPlayer(property.OwnerId);
        if (owner is null)
            return OperationResult.Fail("Mülkün sahibi yok.");
        if (property.IsMortgaged)
            return OperationResult.Fail("İpotekli mülke ev/konak kurulamaz.");
        if (property.Houses >= GameData.MaxBuildingLevel)
            return OperationResult.Fail("Maksimum seviyeye ulaşıldı (4 ev + 1 konak).");
        if (!OwnsFullColorSet(owner, property.Color))
            return OperationResult.Fail("Renk grubunun tamamı aynı oyuncuda ve ipoteksiz olmalı.");
        if (!CanBuildEvenly(property) && !force)
            return OperationResult.Confirm($"Eşit inşa kuralı: '{property.Name}' için diğer mülklerde daha az ev var. Yine de kurulsun mu?");

        PushUndo($"{property.Name}: {(property.Houses + 1 == GameData.MaxBuildingLevel ? "konak" : "ev")} kuruldu");
        owner.Balance -= property.HouseCost;
        property.Houses++;

        string built = property.IsKonak ? "konak" : $"{property.Houses} ev";
        AddLog(GameActionType.HousePurchase, owner.Id,
            $"{owner.Name} '{property.Name}' için {built} kurdu. Maliyet: {property.HouseCost:N0} TL.",
            propertyId, -property.HouseCost);

        NotifyStateChanged();
        string warning = owner.Balance < 0 ? " Bakiye eksiye düştü." : "";
        return OperationResult.Ok($"{property.Name}: {built}.{warning}");
    }

    public OperationResult SellHouse(int propertyId, bool force = false)
    {
        var property = GetProperty(propertyId);
        if (property is null || property.Type != PropertyType.Arsa || property.Houses == 0)
            return OperationResult.Fail("Satılacak ev/konak yok.");
        if (FinishLock() is { } sellHouseLock)
            return sellHouseLock;

        var owner = GetPlayer(property.OwnerId);
        if (owner is null)
            return OperationResult.Fail("Mülkün sahibi yok.");
        if (!CanSellEvenly(property) && !force)
            return OperationResult.Confirm($"Eşit inşa kuralı: '{property.Name}' için diğer mülklerde daha çok ev var. Yine de satılsın mı?");

        int refund = property.HouseCost * GameData.HouseSaleRefundPercent / 100;
        PushUndo($"{property.Name}: ev/konak satıldı ({refund:N0} TL)");
        owner.Balance += refund;
        property.Houses--;

        AddLog(GameActionType.HouseSale, owner.Id,
            $"{owner.Name} '{property.Name}' için ev/konak sattı. İade: {refund:N0} TL.",
            propertyId, refund);

        NotifyStateChanged();
        return OperationResult.Ok($"{property.Name}: iade {refund:N0} TL.");
    }

    public OperationResult MortgageProperty(int propertyId)
    {
        var property = GetProperty(propertyId);
        var owner = GetPlayer(property?.OwnerId);
        if (property is null || owner is null)
            return OperationResult.Fail("Mülkün sahibi yok.");
        if (FinishLock() is { } mortgageLock)
            return mortgageLock;
        if (property.IsMortgaged)
            return OperationResult.Fail("Mülk zaten ipotekli.");
        if (GroupHasHouses(property))
            return OperationResult.Fail("Renk grubunda ev/konak varken ipotek edilemez.");

        int value = property.MortgageValue;
        PushUndo($"{property.Name}: ipotek ({value:N0} TL)");
        property.IsMortgaged = true;
        owner.Balance += value;
        AddLog(GameActionType.Mortgage, owner.Id,
            $"{owner.Name} '{property.Name}' mülkünü ipotek etti. Alınan: {value:N0} TL.", propertyId, value);

        NotifyStateChanged();
        return OperationResult.Ok($"{property.Name} ipotek edildi: +{value:N0} TL.");
    }

    public OperationResult UnmortgageProperty(int propertyId)
    {
        var property = GetProperty(propertyId);
        var owner = GetPlayer(property?.OwnerId);
        if (property is null || owner is null)
            return OperationResult.Fail("Mülkün sahibi yok.");
        if (FinishLock() is { } unmortgageLock)
            return unmortgageLock;
        if (!property.IsMortgaged)
            return OperationResult.Fail("Mülk ipotekli değil.");

        int cost = property.UnmortgageCost;
        PushUndo($"{property.Name}: ipotek kaldırıldı ({cost:N0} TL)");
        owner.Balance -= cost;
        property.IsMortgaged = false;
        AddLog(GameActionType.Unmortgage, owner.Id,
            $"{owner.Name} '{property.Name}' ipoteğini kaldırdı. Maliyet: {cost:N0} TL (+%{GameData.UnmortgageFeePercent} işlem ücreti dahil).",
            propertyId, -cost);

        NotifyStateChanged();
        string warning = owner.Balance < 0 ? " Bakiye eksiye düştü." : "";
        return OperationResult.Ok($"{property.Name} ipoteği kaldırıldı: -{cost:N0} TL.{warning}");
    }

    public OperationResult SellPropertyToKamuFonu(int propertyId)
    {
        var property = GetProperty(propertyId);
        var owner = GetPlayer(property?.OwnerId);
        if (property is null || owner is null)
            return OperationResult.Fail("Mülkün sahibi yok.");
        if (FinishLock() is { } kamuSaleLock)
            return kamuSaleLock;
        if (property.IsMortgaged)
            return OperationResult.Fail("İpotekli mülk Kamu Fonu'na satılamaz.");
        if (property.Houses > 0)
            return OperationResult.Fail("Önce ev/konak satılmalı.");

        int saleValue = GetKamuFonuSaleValue(property);
        PushUndo($"{property.Name}: Kamu Fonu'na satıldı ({saleValue:N0} TL)");
        owner.Balance += saleValue;
        owner.RemoveProperty(propertyId);
        property.OwnerId = null;
        AddLog(GameActionType.KamuFonuSale, owner.Id,
            $"{owner.Name} '{property.Name}' mülkünü Kamu Fonu'na sattı. Alınan: {saleValue:N0} TL (%{Rules.PropertyValuePercent}).",
            propertyId, saleValue);

        NotifyStateChanged();
        return OperationResult.Ok($"{property.Name} Kamu Fonu'na satıldı: +{saleValue:N0} TL.");
    }

    #endregion

    #region Kira

    public RentQuote CalculateRent(int propertyId, int diceSum, RentModifier modifier = RentModifier.Normal)
    {
        var property = GetProperty(propertyId);
        if (property is null)
            return new RentQuote(0, "Mülk bulunamadı.");

        var owner = GetPlayer(property.OwnerId);
        if (owner is null)
            return new RentQuote(0, "Mülk sahipsiz; kira alınmaz.");
        if (property.IsMortgaged)
            return new RentQuote(0, "Mülk ipotekli; kira alınmaz.");

        return property.Type switch
        {
            PropertyType.Arsa => CalculatePropertyRent(property, owner),
            PropertyType.UgrakNoktasi => CalculateRailroadRent(property, owner, modifier),
            PropertyType.KamuHizmetti => CalculateUtilityRent(property, owner, diceSum, modifier),
            _ => new RentQuote(0, "Bu karede kira yok.")
        };
    }

    private RentQuote CalculatePropertyRent(Property property, Player owner)
    {
        if (property.Houses > 0)
        {
            int amount = property.Houses switch
            {
                1 => property.Rent1House,
                2 => property.Rent2Houses,
                3 => property.Rent3Houses,
                4 => property.Rent4Houses,
                _ => property.RentHotel
            };
            string label = property.IsKonak ? "konak" : $"{property.Houses} ev";
            return new RentQuote(amount, $"{property.Name} — {label} kirası: {amount:N0} TL");
        }

        // Resmî kural: renk setinin tamamı aynı oyuncudaysa boş arsalar iki kat kira getirir.
        // Setin bir üyesinin ipotekli olması bu hakkı kaldırmaz; ipotekli mülkün kendisi ise
        // zaten kira getirmez (CalculateRent'te engellenir). İnşa hakkı ayrıca ipoteksizlik ister.
        if (OwnsFullColorSetForRent(owner, property.Color))
        {
            return new RentQuote(property.FullSetRent,
                $"{property.Name} — boş arsa, tam renk seti (iki kat): {property.FullSetRent:N0} TL");
        }

        return new RentQuote(property.BaseRent,
            $"{property.Name} — boş arsa kirası: {property.BaseRent:N0} TL");
    }

    private RentQuote CalculateRailroadRent(Property property, Player owner, RentModifier modifier)
    {
        int ownedCount = OwnedRailroadCount(owner.Id);
        int baseAmount = ownedCount switch
        {
            1 => property.RailroadRent1,
            2 => property.RailroadRent2,
            3 => property.RailroadRent3,
            _ => property.RailroadRent4
        };

        if (modifier == RentModifier.NasipUgrakNoktasi)
        {
            int boosted = (int)Math.Ceiling(baseAmount * GameData.UgrakNoktasiCardRentPercent / 100.0);
            return new RentQuote(boosted,
                $"{property.Name} — {ownedCount} Uğrak Noktası, Nasip {GameData.RatioText(GameData.UgrakNoktasiCardRentPercent)} kat: {boosted:N0} TL");
        }

        return new RentQuote(baseAmount,
            $"{property.Name} — {ownedCount} Uğrak Noktası: {baseAmount:N0} TL");
    }

    private RentQuote CalculateUtilityRent(Property property, Player owner, int diceSum, RentModifier modifier)
    {
        if (diceSum <= 0)
            return new RentQuote(0, "Kamu Hizmeti kirası için zar toplamı girilmeli.");

        if (modifier == RentModifier.NasipKamuHizmeti)
        {
            int boosted = diceSum * GameData.UtilityCardRentMultiplier;
            return new RentQuote(boosted,
                $"{property.Name} — Nasip: zar toplamı {diceSum} × {GameData.UtilityCardRentMultiplier} = {boosted:N0} TL");
        }

        int ownedCount = OwnedUtilityCount(owner.Id);
        int multiplier = ownedCount >= 2 ? property.UtilityMultiplier2 : property.UtilityMultiplier1;
        int amount = diceSum * multiplier;
        return new RentQuote(amount,
            $"{property.Name} — {ownedCount} Kamu Hizmeti, zar {diceSum} × {multiplier} = {amount:N0} TL");
    }

    public OperationResult PayRent(int payerId, int propertyId, int amount, string? explanation = null)
    {
        var payer = GetPlayer(payerId);
        var property = GetProperty(propertyId);
        if (payer is null || property is null)
            return OperationResult.Fail("Oyuncu veya mülk bulunamadı.");
        if (FinishLock() is { } rentLock)
            return rentLock;

        var owner = GetPlayer(property.OwnerId);
        if (owner is null)
            return OperationResult.Fail("Mülk sahipsiz; kira alınmaz.");
        if (owner.Id == payer.Id)
            return OperationResult.Fail("Sahip kendi mülkünün kirasını ödemez.");
        if (amount <= 0)
            return OperationResult.Fail("Kira tutarı 0'dan büyük olmalı.");

        PushUndo($"{payer.Name} → {owner.Name}: {amount:N0} TL kira ({property.Name})");
        payer.Balance -= amount;
        owner.Balance += amount;

        string description = $"{payer.Name} '{property.Name}' için {owner.Name}'e {amount:N0} TL kira ödedi.";
        if (!string.IsNullOrWhiteSpace(explanation))
            description += $" ({explanation})";
        AddLog(GameActionType.RentPayment, payer.Id, description, propertyId, -amount);

        NotifyStateChanged();
        string warning = payer.Balance < 0 ? " Bakiye eksiye düştü." : "";
        return OperationResult.Ok($"Kira ödendi: {amount:N0} TL.{warning}");
    }

    #endregion

    #region Kartlar

    /// <summary>Destede kalan (henüz çekilmemiş) kart sayısı.</summary>
    public int DeckRemaining(CardType type) =>
        type == CardType.Nasip ? State.NasipDeck.Count : State.KamuFonuDeck.Count;

    /// <summary>Bir destenin tam boyutu (tek doğruluk kaynağı: GameData).</summary>
    public static int DeckSize(CardType type) =>
        type == CardType.Nasip ? GameData.NasipCards.Length : GameData.KamuFonuCards.Length;

    /// <summary>
    /// Deste karışık sıralıdır; destenin en üstündeki kart çekilir ve desteden düşer.
    /// Deste tükendiğinde tüm kartlar karıştırılıp yeniden konur (16 çekilişte bir yenileme).
    /// </summary>
    public Card? DrawCard(CardType type)
    {
        if (IsFinishPending)
            return null;

        var deck = type == CardType.Nasip ? State.NasipDeck : State.KamuFonuDeck;
        var source = GetCardSet(type);

        if (deck.Count == 0)
            deck.AddRange(CreateShuffledDeck(source));

        if (deck.Count == 0)
            return null;

        // Anlık görüntü, kart desteden düşmeden önce alınmalı; yoksa geri alınan
        // çekiliş desteyi geri getirmez.
        var card = deck[0];
        PushUndo($"{DeckName(type)} çekildi: {card.Title}");
        deck.RemoveAt(0);
        AddLog(GameActionType.CardDrawn, -1, $"{DeckName(type)} kartı çekildi: {card.Title}");
        NotifyStateChanged();
        return card;
    }

    /// <summary>
    /// Kartın seçilen oyuncuya etkisini uygulamadan önce hesaplar.
    /// Para tutarı ev/konak ve oyuncu sayısına bağlı olduğu için tek kaynak burasıdır.
    /// </summary>
    public CardPreview PreviewCard(Card card, int playerId)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return new CardPreview(CardEffect.TableOnly, 0, "Önce uygulanacak oyuncuyu seçin.");

        switch (card.ActionType)
        {
            case CardActionType.GoToStart:
                return new CardPreview(CardEffect.Money, card.MoneyAmount,
                    $"Başlangıç karesine ilerler; Kamu Fonu'ndan +{card.MoneyAmount:N0} TL alır.", true);

            case CardActionType.ReceiveMoney:
                return new CardPreview(CardEffect.Money, card.MoneyAmount,
                    $"Kamu Fonu'ndan +{card.MoneyAmount:N0} TL alır.");

            case CardActionType.PayMoney:
                return new CardPreview(CardEffect.Money, -card.MoneyAmount,
                    $"Kamu Fonu'na {card.MoneyAmount:N0} TL öder.");

            case CardActionType.PayPerHouse:
                int repair = CalculateRepairCost(player, card);
                return new CardPreview(CardEffect.Money, -repair, RepairExplanation(player, card, repair));

            case CardActionType.PayEachPlayer:
                int others = OtherPlayers(player).Count;
                int totalPaid = others * card.MoneyAmount;
                return new CardPreview(CardEffect.Money, -totalPaid,
                    $"Diğer her oyuncuya {card.MoneyAmount:N0} TL öder ({others} × {card.MoneyAmount:N0} = {totalPaid:N0} TL).");

            case CardActionType.ReceiveFromEach:
                int givers = OtherPlayers(player).Count;
                int totalReceived = givers * card.MoneyAmount;
                return new CardPreview(CardEffect.Money, totalReceived,
                    $"Diğer her oyuncudan {card.MoneyAmount:N0} TL alır ({givers} × {card.MoneyAmount:N0} = {totalReceived:N0} TL).");

            case CardActionType.GoToKodes:
                return new CardPreview(CardEffect.Kodes, 0,
                    "Doğrudan Kodes'e gider; 'Kodes'te' olarak işaretlenir.", true);

            case CardActionType.KodesExitCard:
                if (!CanGrantKodesExitCard)
                    return new CardPreview(CardEffect.TableOnly, 0,
                        $"Oyundaki {GameData.KodesExitCardTotal} çıkış kartının hepsi oyuncularda; " +
                        "bu kartın masada karşılığı yok, uygulamada işlem gerekmez.");
                return new CardPreview(CardEffect.ExitCard, 0,
                    player.KodesExitCardCount == 0
                        ? "Kodes'ten ücretsiz çıkış kartı envantere eklenir."
                        : $"Oyuncunun zaten {player.KodesExitCardCount} çıkış kartı var; yeni kart envantere eklenir " +
                          $"(toplam {player.KodesExitCardCount + 1}).");

            case CardActionType.GoToNearestUgrakNoktasi:
                return new CardPreview(CardEffect.TableOnly, 0, card.Description, true, RentModifier.NasipUgrakNoktasi);

            case CardActionType.GoToNearestKamuHizmeti:
                return new CardPreview(CardEffect.TableOnly, 0, card.Description, true, RentModifier.NasipKamuHizmeti);

            default: // GoToProperty, GoBack3Spaces: yalnızca hareket
                return new CardPreview(CardEffect.TableOnly, 0, card.Description, true);
        }
    }

    public OperationResult ApplyCard(Card card, int playerId)
    {
        var player = GetPlayer(playerId);
        if (player is null)
            return OperationResult.Fail("Oyuncu bulunamadı.");
        if (FinishLock() is { } cardLock)
            return cardLock;

        var preview = PreviewCard(card, playerId);
        if (!preview.AppliesInApp)
            return OperationResult.Ok($"{card.Title}: {preview.Explanation} Uygulamada işlem gerekmez.");

        bool advancesRound = card.ActionType == CardActionType.GoToStart &&
            Rules.TracksRounds && player.Id == BankerPlayerId;
        PushUndo($"{player.Name}: {DeckName(card.Type)} — {card.Title}", advancesRound);
        bool someoneNegative = false;
        string roundNote = "";

        switch (card.ActionType)
        {
            case CardActionType.GoToStart:
                player.Balance += preview.Amount;
                if (advancesRound)
                    roundNote = AdvanceRound();
                break;

            case CardActionType.PayEachPlayer:
                foreach (var other in OtherPlayers(player))
                {
                    player.Balance -= card.MoneyAmount;
                    other.Balance += card.MoneyAmount;
                }
                break;

            case CardActionType.ReceiveFromEach:
                foreach (var other in OtherPlayers(player))
                {
                    other.Balance -= card.MoneyAmount;
                    player.Balance += card.MoneyAmount;
                    if (other.Balance < 0)
                        someoneNegative = true;
                }
                break;

            case CardActionType.GoToKodes:
                player.IsInKodes = true;
                break;

            case CardActionType.KodesExitCard:
                // Masada toplam 2 kart var; ikisi de oyunculardaysa fazlası dağıtılmaz
                // (PreviewCard bu durumda TableOnly döner, buraya normalde gelinmez).
                if (CanGrantKodesExitCard)
                    player.KodesExitCardCount++;
                break;

            default: // Money etkili kartlar: ReceiveMoney, PayMoney, PayPerHouse
                player.Balance += preview.Amount;
                break;
        }

        string detail = $"{player.Name} '{card.Title}' — {preview.Explanation}{roundNote}";
        var actionType = card.ActionType == CardActionType.GoToKodes
            ? GameActionType.KodesEntry
            : GameActionType.CardApplied;
        AddLog(actionType, player.Id, detail, -1, preview.Amount);

        NotifyStateChanged();

        string warning = "";
        if (someoneNegative)
            warning = " Bazı oyuncuların bakiyesi eksiye düştü.";
        if (player.Balance < 0)
            warning += " Bakiye eksiye düştü; iflas işaretlemek bankacının kararı.";
        return OperationResult.Ok(detail + warning);
    }

    private List<Player> OtherPlayers(Player player) =>
        State.Players.Where(p => p.Id != player.Id && !p.IsBankrupt).ToList();

    private (int Houses, int Konak) CountStructures(Player player)
    {
        int houses = 0, konak = 0;
        foreach (int propertyId in player.OwnedPropertyIds)
        {
            var property = GetProperty(propertyId);
            if (property is null || property.Type != PropertyType.Arsa)
                continue;

            if (property.IsKonak)
                konak++;
            else
                houses += property.Houses;
        }
        return (houses, konak);
    }

    private int CalculateRepairCost(Player player, Card card)
    {
        var (houses, konak) = CountStructures(player);
        return houses * card.HouseCost + konak * card.HotelCost;
    }

    private string RepairExplanation(Player player, Card card, int total)
    {
        var (houses, konak) = CountStructures(player);
        string detail = $"Tadilat masrafı: {houses} ev × {card.HouseCost:N0}";
        if (konak > 0)
            detail += $" + {konak} konak × {card.HotelCost:N0}";
        return $"{detail} = {total:N0} TL öder.";
    }

    public static string DeckName(CardType type) =>
        type == CardType.Nasip ? "Nasip" : "Kamu Fonu";

    #endregion

    #region Geri Alma

    public OperationResult UndoLast()
    {
        if (_undoStack.Count == 0)
            return OperationResult.Fail("Geri alınacak işlem yok.");

        var snapshot = _undoStack[^1];
        _undoStack.RemoveAt(_undoStack.Count - 1);

        var restored = GameSerializer.FromJson(snapshot.StateJson);
        if (restored is null)
            return OperationResult.Fail("Geri alma kaydı okunamadı.");

        // Günlük geri alma ile silinmez; bankacının kaydı eksiksiz kalır ve
        // "geri alındı" satırı altına eklenir. Bu yüzden canlı günlük korunur.
        var log = State.GameLog;
        State = restored;
        State.GameLog = log;

        RebuildOwnedProperties();
        AddLog(GameActionType.Undo, -1, $"Geri alındı: {snapshot.Description}");

        NotifyStateChanged();

        // Bekleyen kart paneli gibi UI durumları, geri alınan işlemin ne olduğunu
        // bilmek zorunda; açıklama olayla birlikte yayınlanır.
        Undone?.Invoke(snapshot.Description);
        return OperationResult.Ok($"Geri alındı: {snapshot.Description}");
    }

    private void PushUndo(string description, bool advancesRound = false)
    {
        LastUndoDescription = description;
        _undoStack.Add(new UndoSnapshot(description, GameSerializer.ToJson(State), advancesRound));
        while (_undoStack.Count > MaxUndoSteps)
            _undoStack.RemoveAt(0);
    }

    private OperationResult? FinishLock() =>
        IsFinishPending ? OperationResult.Fail(FinishPendingMessage) : null;

    #endregion

    #region Yardımcılar

    public Player? GetPlayer(int? playerId) =>
        playerId is null ? null : State.Players.FirstOrDefault(p => p.Id == playerId.Value);

    public Property? GetProperty(int? id) =>
        id is null ? null : State.Properties.FirstOrDefault(p => p.Id == id.Value);

    public List<Property> GetPlayerProperties(int playerId) =>
        State.Properties.Where(p => p.OwnerId == playerId).ToList();

    public List<Property> GetPropertiesByColor(PropertyColor color)
    {
        if (!GameData.ColorGroups.TryGetValue(color, out var ids))
            return new List<Property>();

        return ids.Select(id => GetProperty(id))
            .Where(p => p is not null)
            .Cast<Property>()
            .ToList();
    }

    public bool OwnsFullColorSet(Player? player, PropertyColor color)
    {
        if (player is null || !GameData.ColorGroups.TryGetValue(color, out var groupIds))
            return false;

        return groupIds.All(id =>
        {
            var property = GetProperty(id);
            return property is not null && property.OwnerId == player.Id && !property.IsMortgaged;
        });
    }

    /// <summary>
    /// Renk grubunun tamamı oyuncuda mı — ipotek durumundan bağımsız. Kira için kullanılır:
    /// resmî kuralda set tamamsa bir üye ipotekli olsa da diğer boş arsalar iki kat kira getirir;
    /// ipotekli mülkün kendisi kira getirmez (CalculateRent'te engellenir).
    /// İnşa hakkı için <see cref="OwnsFullColorSet"/> ayrıca ipoteksiz olmayı gerektirir.
    /// </summary>
    public bool OwnsFullColorSetForRent(Player? player, PropertyColor color)
    {
        if (player is null || !GameData.ColorGroups.TryGetValue(color, out var groupIds))
            return false;

        return groupIds.All(id => GetProperty(id)?.OwnerId == player.Id);
    }

    public bool CanBuildEvenly(Property property)
    {
        if (!GameData.ColorGroups.TryGetValue(property.Color, out var groupIds))
            return false;

        int minHouses = groupIds.Min(id => GetProperty(id)?.Houses ?? 0);
        return property.Houses <= minHouses;
    }

    public bool CanSellEvenly(Property property)
    {
        if (!GameData.ColorGroups.TryGetValue(property.Color, out var groupIds))
            return false;

        int maxHouses = groupIds.Max(id => GetProperty(id)?.Houses ?? 0);
        return property.Houses >= maxHouses;
    }

    public bool GroupHasHouses(Property property)
    {
        if (property.Type != PropertyType.Arsa || !GameData.ColorGroups.TryGetValue(property.Color, out var groupIds))
            return false;

        return groupIds.Any(id => (GetProperty(id)?.Houses ?? 0) > 0);
    }

    private int OwnedRailroadCount(int playerId) =>
        GameData.RailroadIds.Count(id =>
        {
            var property = GetProperty(id);
            return property is not null && property.OwnerId == playerId && !property.IsMortgaged;
        });

    private int OwnedUtilityCount(int playerId) =>
        GameData.UtilityIds.Count(id =>
        {
            var property = GetProperty(id);
            return property is not null && property.OwnerId == playerId && !property.IsMortgaged;
        });

    private void RebuildOwnedProperties()
    {
        foreach (var player in State.Players)
            player.OwnedPropertyIds.Clear();

        foreach (var property in State.Properties)
        {
            if (property.OwnerId is int ownerId)
                GetPlayer(ownerId)?.AddProperty(property.Id);
        }
    }

    private void RecalculateLogCounter() =>
        _logEntryIdCounter = State.GameLog.Count > 0 ? State.GameLog.Max(l => l.Id) + 1 : 1;

    private string BalanceMessage(Player player) =>
        player.Balance < 0
            ? $"{player.Name} bakiyesi eksiye düştü ({player.Balance:N0} TL). İflas işaretlemek bankacının kararı."
            : $"{player.Name} bakiyesi: {player.Balance:N0} TL.";

    private void AddLog(GameActionType actionType, int playerId, string description, int propertyId = -1, int amount = 0)
    {
        var player = GetPlayer(playerId);
        State.GameLog.Add(new GameLogEntry
        {
            Id = _logEntryIdCounter++,
            Timestamp = DateTime.Now,
            PlayerId = playerId,
            PlayerName = player?.Name ?? "Sistem",
            ActionType = actionType,
            Description = description,
            Amount = amount,
            PropertyId = propertyId
        });
    }

    private void NotifyStateChanged() => StateChanged?.Invoke();

    #endregion

    #region Kurulum

    private GameState CreateNewState()
    {
        var def = TemplateRules.CreateDefault();
        return new GameState
        {
            BoardName = def.Name,
            Settings = def.Settings,
            Properties = def.Properties.Select(CloneProperty).ToList(),
            NasipCardSet = def.NasipCards.Select(CloneCard).ToList(),
            KamuFonuCardSet = def.KamuFonuCards.Select(CloneCard).ToList(),
            NasipDeck = CreateShuffledDeck(def.NasipCards),
            KamuFonuDeck = CreateShuffledDeck(def.KamuFonuCards)
        };
    }

    private static Card CloneCard(Card c) => new()
    {
        Id = c.Id,
        Type = c.Type,
        Title = c.Title,
        Description = c.Description,
        ActionType = c.ActionType,
        TargetPosition = c.TargetPosition,
        MoneyAmount = c.MoneyAmount,
        HouseCost = c.HouseCost,
        HotelCost = c.HotelCost
    };

    private static Property CloneProperty(Property source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Type = source.Type,
        Color = source.Color,
        ColorHex = source.ColorHex,
        Price = source.Price,
        BaseRent = source.BaseRent,
        FullSetRent = source.FullSetRent,
        Rent1House = source.Rent1House,
        Rent2Houses = source.Rent2Houses,
        Rent3Houses = source.Rent3Houses,
        Rent4Houses = source.Rent4Houses,
        RentHotel = source.RentHotel,
        HouseCost = source.HouseCost,
        RailroadRent1 = source.RailroadRent1,
        RailroadRent2 = source.RailroadRent2,
        RailroadRent3 = source.RailroadRent3,
        RailroadRent4 = source.RailroadRent4,
        UtilityMultiplier1 = source.UtilityMultiplier1,
        UtilityMultiplier2 = source.UtilityMultiplier2
    };

    /// <summary>Çekilmemiş kartların sırasını korur, metin/tutarlarını ana setle eşitler.</summary>
    private static List<Card> SyncDeckWithSet(List<Card> deck, IReadOnlyList<Card> set)
    {
        var byId = set.ToDictionary(c => c.Id);
        return deck.Select(c => byId.TryGetValue(c.Id, out var master) ? CloneCard(master) : CloneCard(c)).ToList();
    }

    private List<Card> CreateShuffledDeck(IEnumerable<Card> sourceCards)
    {
        var cards = sourceCards.Select(CloneCard).ToList();

        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
        return cards;
    }

    #endregion
}
