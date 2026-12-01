using System.Text.Json;
using System.Text.Json.Serialization;
using TontikMonopoly.Core.Models;

namespace TontikMonopoly.Core.Services;

public static class GameSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string ToJson(GameState state)
    {
        state.LastSaved = DateTime.Now;
        return JsonSerializer.Serialize(state, Options);
    }

    public static string ToJson<T>(T value) => JsonSerializer.Serialize(value, Options);

    public static T? FromJson<T>(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return default;

        try
        {
            return JsonSerializer.Deserialize<T>(json, Options);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    public static GameState? FromJson(string json) => FromJson<GameState>(json);

    public static GameState Clone(GameState state) =>
        FromJson<GameState>(ToJson(state)) ?? new GameState();
}
