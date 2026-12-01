using Microsoft.JSInterop;
using TontikMonopoly.Core.Models;
using TontikMonopoly.Core.Services;

namespace TontikMonopoly.Web.Services;

public class HistoryStore
{
    private const string HistoryKey = "history-v1";
    private readonly IJSRuntime _js;
    private readonly GameSession _session;
    private readonly List<SessionMemory> _memories = new();
    private bool _loaded;

    public HistoryStore(IJSRuntime js, GameSession session)
    {
        _js = js;
        _session = session;
    }

    public IReadOnlyList<SessionMemory> Memories =>
        _memories.OrderByDescending(m => m.EndedAt).ToList();

    public event Action? Changed;

    public async Task LoadAsync()
    {
        if (_loaded)
            return;

        _loaded = true;

        try
        {
            string? json = await _js.InvokeAsync<string?>("tontik.get", HistoryKey);
            if (string.IsNullOrWhiteSpace(json))
                return;

            var list = GameSerializer.FromJson<List<SessionMemory>>(json);
            if (list is null)
                return;

            _memories.Clear();
            _memories.AddRange(list);
        }
        catch
        {
            // Geçmiş okunamazsa boş liste ile devam edilir.
        }
    }

    public async Task AddAsync(SessionMemory memory)
    {
        _memories.Add(memory);
        await SaveAsync();
        Changed?.Invoke();
    }

    public async Task RemoveAsync(string id)
    {
        if (_memories.RemoveAll(m => m.Id == id) > 0)
        {
            await SaveAsync();
            Changed?.Invoke();
        }
    }

    public async Task MergeAsync(IEnumerable<SessionMemory> memories)
    {
        int added = 0;
        foreach (var memory in memories)
        {
            if (string.IsNullOrWhiteSpace(memory.Id) || _memories.Any(m => m.Id == memory.Id))
                continue;

            _memories.Add(memory);
            added++;
        }

        if (added > 0)
        {
            await SaveAsync();
            Changed?.Invoke();
        }
    }

    private async Task SaveAsync()
    {
        try
        {
            await _js.InvokeVoidAsync("tontik.set", HistoryKey, GameSerializer.ToJson(_memories));
        }
        catch
        {
            // Depolama başarısız olursa anılar yalnızca bellekte kalır; kullanıcı bilmeli.
            _session.ReportStorageFailure("Anılar");
        }
    }
}
