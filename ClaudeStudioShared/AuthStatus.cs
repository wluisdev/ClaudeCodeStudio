using System;
using System.Text.Json;

namespace ClaudeStudioShared;

/// <summary>
/// The parts of <c>claude auth status</c> the sign-in gate needs. The CLI is
/// the source of truth for non-account logins (API key, ANTHROPIC_AUTH_TOKEN
/// gateways, cloud providers) that never write <c>oauthAccount</c> to
/// <c>~/.claude.json</c>.
/// </summary>
public sealed class AuthStatus
{
    public AuthStatus(bool loggedIn, string? authMethod, string? apiProvider)
    {
        LoggedIn = loggedIn;
        AuthMethod = authMethod;
        ApiProvider = apiProvider;
    }

    public bool LoggedIn { get; }
    public string? AuthMethod { get; }
    public string? ApiProvider { get; }

    /// <summary>Parses the JSON <c>claude auth status</c> prints (on exit 0 and 1 alike); null when it isn't that shape.</summary>
    public static AuthStatus? Parse(string? output)
    {
        if (string.IsNullOrWhiteSpace(output)) return null;
        var text = output!.Trim();
        // Tolerate a stray line before the JSON (warnings, update notices).
        var start = text.IndexOf('{');
        var end = text.LastIndexOf('}');
        if (start < 0 || end <= start) return null;
        try
        {
            using var doc = JsonDocument.Parse(text.Substring(start, end - start + 1));
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("loggedIn", out var li)
                || (li.ValueKind != JsonValueKind.True && li.ValueKind != JsonValueKind.False))
                return null;
            return new AuthStatus(li.GetBoolean(), Str(root, "authMethod"), Str(root, "apiProvider"));
        }
        catch (JsonException) { return null; }
    }

    /// <summary>
    /// Short label for the title bar when there is no Claude account to show,
    /// e.g. "API key" or "Amazon Bedrock". Null for a claude.ai login or when
    /// signed out.
    /// </summary>
    public string? MethodLabel()
    {
        if (!LoggedIn) return null;

        var provider = (ApiProvider ?? "").ToLowerInvariant();
        if (provider.Contains("bedrock")) return "Amazon Bedrock";
        if (provider.Contains("vertex")) return "Google Vertex AI";
        if (provider.Contains("foundry")) return "Microsoft Foundry";

        switch ((AuthMethod ?? "").ToLowerInvariant())
        {
            case "":
            case "none":
            case "claude.ai":
                return null;
            case "api_key":
                return "API key";
            case "oauth_token":
                return "Auth token";
            default:
                var raw = AuthMethod!.Replace('_', ' ').Trim();
                return raw.Length == 0 ? null : char.ToUpperInvariant(raw[0]) + raw.Substring(1);
        }
    }

    private static string? Str(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
