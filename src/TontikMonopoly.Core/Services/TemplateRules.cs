using System.Text.Json;
using System.Text.RegularExpressions;
using TontikMonopoly.Core.Data;
using TontikMonopoly.Core.Models;

namespace TontikMonopoly.Core.Services;

/// <summary>
/// Şablonun tek doğrulama kapısı. Eksik veya bozuk alanları GameData varsayılanlarıyla
/// tamamlar; kural motorunun bel bağladığı yapısal kimlikleri (Id, Type, Color, ActionType,
/// TargetPosition) her zaman GameData'dan alır ki set ve kart kuralları bozulmasın.
/// </summary>
public static partial class TemplateRules
{
    public static GameTemplate CreateDefault() => Normalize(null);

    public static GameTemplate Clone(GameTemplate template) =>
        GameSerializer.FromJson<GameTemplate>(GameSerializer.ToJson(template)) ?? CreateDefault();

    public static GameTemplate Normalize(GameTemplate? source)
    {
        var settings = new GameSettings
        {
            StartMoney = source?.Settings?.StartMoney ?? GameData.StartMoney,
            PassStartBonus = source?.Settings?.PassStartBonus ?? GameData.PassStartBonus,
            KodesFine = source?.Settings?.KodesFine ?? GameData.KodesFine
        };
        settings.Normalize();

        var byId = source?.Properties?
            .Where(p => p is not null)
            .GroupBy(p => p.Id)
            .ToDictionary(g => g.Key, g => g.Last()) ?? new Dictionary<int, Property>();

        var properties = GameData.BoardProperties
            .Select(def => NormalizeProperty(def, byId.TryGetValue(def.Id, out var custom) ? custom : null))
            .ToList();

        return new GameTemplate
        {
            Type = GameData.TemplateArchiveType,
            Name = CleanText(source?.Name, GameData.DefaultBoardName, GameData.MaxBoardNameLength),
            Settings = settings,
            Properties = properties,
            NasipCards = NormalizeCards(GameData.NasipCards, source?.NasipCards, settings.PassStartBonus),
            KamuFonuCards = NormalizeCards(GameData.KamuFonuCards, source?.KamuFonuCards, settings.PassStartBonus)
        };
    }

    /// <summary>Oturum durumundan temiz (sahipsiz/yapısız) şablon kopyası çıkarır.</summary>
    public static GameTemplate FromState(GameState state)
    {
        // Eski kayıtlarda kart seti alanı olmayabilir: destede kalan kartlardaki özel metinleri de yakala.
        var nasipBase = MergeDeckFallback(GameData.NasipCards, state.NasipDeck);
        var kamuBase = MergeDeckFallback(GameData.KamuFonuCards, state.KamuFonuDeck);

        var source = new GameTemplate
        {
            Name = state.BoardName,
            Settings = state.Settings ?? new GameSettings(),
            Properties = state.Properties ?? new List<Property>(),
            NasipCards = state.NasipCardSet is { Count: > 0 } ? state.NasipCardSet : nasipBase,
            KamuFonuCards = state.KamuFonuCardSet is { Count: > 0 } ? state.KamuFonuCardSet : kamuBase
        };
        return Normalize(source);
    }

    public static bool IsCustomized(GameTemplate template)
    {
        var t = Normalize(template);
        var d = CreateDefault();

        if (t.Name != d.Name || !SettingsEqual(t.Settings, d.Settings))
            return true;

        for (int i = 0; i < d.Properties.Count; i++)
        {
            if (!PropertyEqual(t.Properties[i], d.Properties[i]))
                return true;
        }

        return CardsDiffer(t.NasipCards, d.NasipCards) || CardsDiffer(t.KamuFonuCards, d.KamuFonuCards);
    }

    public static Property ResetProperty(Property current)
    {
        var def = GameData.BoardProperties.First(p => p.Id == current.Id);
        return NormalizeProperty(def, null);
    }

    public static Card ResetCard(Card current)
    {
        var def = (current.Type == CardType.Nasip ? GameData.NasipCards : GameData.KamuFonuCards)
            .First(c => c.Id == current.Id);
        return CloneCard(def);
    }

    public static bool PropertyDiffersFromDefault(Property property)
    {
        var def = GameData.BoardProperties.FirstOrDefault(p => p.Id == property.Id);
        return def is not null && !PropertyEqual(NormalizeProperty(def, property), NormalizeProperty(def, null));
    }

    public static bool CardDiffersFromDefault(Card card)
    {
        var def = (card.Type == CardType.Nasip ? GameData.NasipCards : GameData.KamuFonuCards)
            .FirstOrDefault(c => c.Id == card.Id);
        return def is not null && !CardEqual(CloneCard(card), CloneCard(def));
    }

    /// <summary>
    /// Şablon JSON'unu veya oturum/anı yedeğini okuyup tahta şablonu çıkarır.
    /// Böylece bir arkadaşın yalnızca oturum yedeği paylaşması da tahtayı aktarmaya yeter.
    /// </summary>
    public static bool TryParseImport(string json, out GameTemplate template, out string error)
    {
        template = CreateDefault();
        error = "";

        if (string.IsNullOrWhiteSpace(json))
        {
            error = "Dosya boş.";
            return false;
        }

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                error = "Geçerli bir Tontikopoly şablonu değil.";
                return false;
            }

            if (root.TryGetProperty("state", out _) || root.TryGetProperty("State", out _))
            {
                var archive = GameSerializer.FromJson<TontikArchive>(json);
                var state = archive?.State?.Properties?.Count > 0
                    ? archive.State
                    : GameSerializer.FromJson<SessionMemory>(json)?.State;
                if (state?.Properties is not { Count: > 0 })
                {
                    error = "Yedekte tahta bilgisi bulunamadı.";
                    return false;
                }
                template = FromState(state);
                return true;
            }

            if (root.TryGetProperty("players", out _) || root.TryGetProperty("boardName", out _) ||
                root.TryGetProperty("Players", out _) || root.TryGetProperty("BoardName", out _))
            {
                var state = GameSerializer.FromJson<GameState>(json);
                if (state?.Properties is not { Count: > 0 })
                {
                    error = "Kayıtta tahta bilgisi bulunamadı.";
                    return false;
                }
                template = FromState(state);
                return true;
            }

            var candidate = GameSerializer.FromJson<GameTemplate>(json);
            bool hasSquares = candidate?.Properties?.Any(p => GameData.BoardProperties.Any(d => d.Id == p.Id)) == true;
            bool hasCards = candidate?.NasipCards?.Count > 0 || candidate?.KamuFonuCards?.Count > 0;
            if (!hasSquares && !hasCards)
            {
                error = "Dosyada özelleştirilebilir kare veya kart bulunamadı.";
                return false;
            }

            template = Normalize(candidate);
            return true;
        }
        catch (JsonException)
        {
            error = "JSON dosyası okunamadı.";
            return false;
        }
    }

    /// <summary>İndirilen şablon dosyası adı için Türkçe karakterleri sadeleştirilmiş kısa ad.</summary>
    public static string FileSlug(string? name)
    {
        string text = CleanText(name, "ozel-tahta", GameData.MaxBoardNameLength).ToLowerInvariant()
            .Replace('ç', 'c').Replace('ğ', 'g').Replace('ı', 'i')
            .Replace('ö', 'o').Replace('ş', 's').Replace('ü', 'u');

        var chars = text.Select(c => char.IsAsciiLetterOrDigit(c) ? c : '-').ToArray();
        string slug = CollapseDashesRegex().Replace(new string(chars), "-").Trim('-');
        if (slug.Length == 0)
            return "ozel-tahta";
        return slug.Length <= 40 ? slug : slug[..40].Trim('-');
    }

    public static string CleanText(string? value, string fallback, int maxLength)
    {
        // Fallback de sınıra uygun kesilir ki Normalize her zaman idempotent kalsın:
        // Normalize(Normalize(x)) == Normalize(x).
        string safeFallback = fallback.Length <= maxLength ? fallback : fallback[..maxLength];
        string text = (value ?? "").Trim();
        if (text.Length == 0)
            return safeFallback;
        return text.Length <= maxLength ? text : text[..maxLength];
    }

    private static Property NormalizeProperty(Property def, Property? custom) => new()
    {
        Id = def.Id,
        Type = def.Type,
        Color = def.Color,
        Name = CleanText(custom?.Name, def.Name, GameData.MaxSquareNameLength),
        ColorHex = NormalizeHex(custom?.ColorHex, def.ColorHex),
        Price = ClampAmount(custom?.Price ?? def.Price, GameData.MaxDeedAmount),
        HouseCost = ClampAmount(custom?.HouseCost ?? def.HouseCost, GameData.MaxDeedAmount),
        BaseRent = ClampAmount(custom?.BaseRent ?? def.BaseRent, GameData.MaxRentAmount),
        FullSetRent = ClampAmount(custom?.FullSetRent ?? def.FullSetRent, GameData.MaxRentAmount),
        Rent1House = ClampAmount(custom?.Rent1House ?? def.Rent1House, GameData.MaxRentAmount),
        Rent2Houses = ClampAmount(custom?.Rent2Houses ?? def.Rent2Houses, GameData.MaxRentAmount),
        Rent3Houses = ClampAmount(custom?.Rent3Houses ?? def.Rent3Houses, GameData.MaxRentAmount),
        Rent4Houses = ClampAmount(custom?.Rent4Houses ?? def.Rent4Houses, GameData.MaxRentAmount),
        RentHotel = ClampAmount(custom?.RentHotel ?? def.RentHotel, GameData.MaxRentAmount),
        RailroadRent1 = ClampAmount(custom?.RailroadRent1 ?? def.RailroadRent1, GameData.MaxRentAmount),
        RailroadRent2 = ClampAmount(custom?.RailroadRent2 ?? def.RailroadRent2, GameData.MaxRentAmount),
        RailroadRent3 = ClampAmount(custom?.RailroadRent3 ?? def.RailroadRent3, GameData.MaxRentAmount),
        RailroadRent4 = ClampAmount(custom?.RailroadRent4 ?? def.RailroadRent4, GameData.MaxRentAmount),
        UtilityMultiplier1 = def.Type == PropertyType.KamuHizmetti
            ? Math.Clamp(custom?.UtilityMultiplier1 ?? def.UtilityMultiplier1, GameData.MinUtilityMultiplier, GameData.MaxUtilityMultiplier)
            : def.UtilityMultiplier1,
        UtilityMultiplier2 = def.Type == PropertyType.KamuHizmetti
            ? Math.Clamp(custom?.UtilityMultiplier2 ?? def.UtilityMultiplier2, GameData.MinUtilityMultiplier, GameData.MaxUtilityMultiplier)
            : def.UtilityMultiplier2
    };

    private static List<Card> NormalizeCards(Card[] defaults, IEnumerable<Card>? custom, int passStartBonus)
    {
        var byId = custom?
            .Where(c => c is not null)
            .GroupBy(c => c.Id)
            .ToDictionary(g => g.Key, g => g.Last()) ?? new Dictionary<int, Card>();

        return defaults.Select(def =>
        {
            byId.TryGetValue(def.Id, out var c);
            int money = ClampAmount(c?.MoneyAmount ?? def.MoneyAmount, GameData.MaxCardAmount);
            // "Başlangıca ilerle" kartı ayrıca değiştirilmediyse geçiş bonusuyla aynı kalsın.
            if (def.ActionType == CardActionType.GoToStart && money == GameData.PassStartBonus)
                money = passStartBonus;

            return new Card
            {
                Id = def.Id,
                Type = def.Type,
                ActionType = def.ActionType,
                TargetPosition = def.TargetPosition,
                Title = CleanText(c?.Title, def.Title, GameData.MaxCardTitleLength),
                Description = CleanText(c?.Description, def.Description, GameData.MaxCardTextLength),
                MoneyAmount = money,
                HouseCost = ClampAmount(c?.HouseCost ?? def.HouseCost, GameData.MaxCardAmount),
                HotelCost = ClampAmount(c?.HotelCost ?? def.HotelCost, GameData.MaxCardAmount)
            };
        }).ToList();
    }

    private static List<Card> MergeDeckFallback(Card[] defaults, IEnumerable<Card>? deck) =>
        NormalizeCards(defaults, deck, GameData.PassStartBonus);

    private static int ClampAmount(int value, int max) => Math.Clamp(value, 0, max);

    public static string NormalizeHex(string? value, string fallback) =>
        value is not null && HexColorRegex().IsMatch(value.Trim()) ? value.Trim().ToUpperInvariant() : fallback;

    private static bool SettingsEqual(GameSettings a, GameSettings b) =>
        a.StartMoney == b.StartMoney && a.PassStartBonus == b.PassStartBonus && a.KodesFine == b.KodesFine;

    private static bool PropertyEqual(Property a, Property b) =>
        a.Name == b.Name && string.Equals(a.ColorHex, b.ColorHex, StringComparison.OrdinalIgnoreCase) &&
        a.Price == b.Price && a.HouseCost == b.HouseCost &&
        a.BaseRent == b.BaseRent && a.FullSetRent == b.FullSetRent &&
        a.Rent1House == b.Rent1House && a.Rent2Houses == b.Rent2Houses &&
        a.Rent3Houses == b.Rent3Houses && a.Rent4Houses == b.Rent4Houses && a.RentHotel == b.RentHotel &&
        a.RailroadRent1 == b.RailroadRent1 && a.RailroadRent2 == b.RailroadRent2 &&
        a.RailroadRent3 == b.RailroadRent3 && a.RailroadRent4 == b.RailroadRent4 &&
        a.UtilityMultiplier1 == b.UtilityMultiplier1 && a.UtilityMultiplier2 == b.UtilityMultiplier2;

    private static bool CardsDiffer(List<Card> a, List<Card> b) =>
        a.Count != b.Count || a.Zip(b).Any(pair => !CardEqual(pair.First, pair.Second));

    private static bool CardEqual(Card a, Card b) =>
        a.Title == b.Title && a.Description == b.Description &&
        a.MoneyAmount == b.MoneyAmount && a.HouseCost == b.HouseCost && a.HotelCost == b.HotelCost;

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

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex HexColorRegex();

    [GeneratedRegex("-{2,}")]
    private static partial Regex CollapseDashesRegex();
}
