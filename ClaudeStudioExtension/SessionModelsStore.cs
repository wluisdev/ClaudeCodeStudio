using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ClaudeStudioExtension;

// Sidecar store for the model picked per session: %APPDATA%\ClaudeStudio\session-models.json.
// The session JSONL only records the model each turn actually ran on, so an
// alias pick like "opusplan" (Opus while planning, Sonnet otherwise) never
// shows up there — resume and History would report Sonnet. This keeps the
// picker value so both can prefer it; sessions without an entry (older ones,
// terminal-only ones) fall back to the JSONL. Separate from
// SessionTitlesStore on purpose: its HasEntry gates title generation.
public static class SessionModelsStore
{
    private static readonly object _lock = new();
    private static Dictionary<string, string>? _cache;

    private static string StorePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ClaudeStudio", "session-models.json");

    private static Dictionary<string, string> Load()
    {
        lock (_lock)
        {
            if (_cache != null) return _cache;
            try
            {
                if (File.Exists(StorePath))
                {
                    var loaded = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(StorePath));
                    if (loaded != null)
                        _cache = new Dictionary<string, string>(loaded, StringComparer.OrdinalIgnoreCase);
                }
            }
            catch { /* corrupt store — start fresh */ }
            return _cache ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
    }

    public static string? Get(string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId)) return null;
        var store = Load();
        lock (_lock)
            return store.TryGetValue(sessionId, out var m) && !string.IsNullOrWhiteSpace(m) ? m : null;
    }

    public static void Set(string sessionId, string model)
    {
        if (string.IsNullOrWhiteSpace(sessionId) || string.IsNullOrWhiteSpace(model)) return;
        var store = Load();
        lock (_lock)
        {
            if (store.TryGetValue(sessionId, out var current) && current == model) return;
            store[sessionId] = model;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(StorePath)!);
                File.WriteAllText(StorePath, JsonSerializer.Serialize(store, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { /* best effort */ }
        }
    }
}
