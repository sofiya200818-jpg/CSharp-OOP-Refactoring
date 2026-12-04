using System.Net.Http;
using System.Text.Json;

namespace Infra.WebApi;

/// <summary>HTTP-клієнт для публічного Genshin API (genshin.jmp.blue).</summary>
public sealed class GenshinApiClient : IGameDataClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public GenshinApiClient(HttpClient? httpClient = null)
    {
        _http = httpClient ?? new HttpClient();
        _http.BaseAddress ??= new Uri("https://genshin.jmp.blue/");
        _http.Timeout = TimeSpan.FromSeconds(20);
    }

    public Task<IReadOnlyList<string>> GetCharacterIdsAsync(CancellationToken cancellationToken = default) =>
        GetIdListAsync("characters", cancellationToken);

    public Task<IReadOnlyList<string>> GetWeaponIdsAsync(CancellationToken cancellationToken = default) =>
        GetIdListAsync("weapons", cancellationToken);

    private async Task<IReadOnlyList<string>> GetIdListAsync(string endpoint, CancellationToken ct)
    {
        using var response = await _http.GetAsync(endpoint, ct);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        return await JsonSerializer.DeserializeAsync<List<string>>(stream, JsonOptions, ct)
               ?? new List<string>();
    }

    public async Task<ApiCharacter> GetCharacterAsync(string id, CancellationToken cancellationToken = default)
    {
        ValidateId(id);
        using var response = await _http.GetAsync($"characters/{Uri.EscapeDataString(id)}?lang=en", cancellationToken);
        response.EnsureSuccessStatusCode();
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        var root = document.RootElement;
        var name = ReadString(root, "name") ?? Humanize(id);
        var description = ReadString(root, "description") ?? "Опис відсутній у відповіді API.";
        var element = ReadString(root, "vision") ?? ReadString(root, "element") ?? "Unknown";
        var weapon = ReadString(root, "weapon") ?? ReadString(root, "weaponType") ?? "Unknown";
        var rarity = ReadInt(root, "rarity", 4);
        var abilities = ReadAbilities(root);
        return new ApiCharacter(id, name, description, element, weapon, Math.Clamp(rarity, 1, 5), abilities);
    }

    public async Task<ApiWeapon> GetWeaponAsync(string id, CancellationToken cancellationToken = default)
    {
        ValidateId(id);
        using var response = await _http.GetAsync($"weapons/{Uri.EscapeDataString(id)}?lang=en", cancellationToken);
        response.EnsureSuccessStatusCode();
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        var root = document.RootElement;
        var name = ReadString(root, "name") ?? Humanize(id);
        var description = ReadString(root, "description") ?? "Опис відсутній у відповіді API.";
        var type = ReadString(root, "type") ?? ReadString(root, "weaponType") ?? "Unknown";
        var rarity = ReadInt(root, "rarity", 3);
        return new ApiWeapon(id, name, description, type, Math.Clamp(rarity, 1, 5));
    }

    private static string? ReadString(JsonElement root, string property) =>
        root.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static int ReadInt(JsonElement root, string property, int fallback) =>
        root.TryGetProperty(property, out var value) && value.TryGetInt32(out var number) ? number : fallback;

    private static IReadOnlyList<string> ReadAbilities(JsonElement root)
    {
        var result = new List<string>();
        foreach (var property in new[] { "skillTalents", "passiveTalents" })
        {
            if (!root.TryGetProperty(property, out var array) || array.ValueKind != JsonValueKind.Array) continue;
            foreach (var item in array.EnumerateArray())
            {
                var abilityName = ReadString(item, "name");
                var description = ReadString(item, "description");
                if (!string.IsNullOrWhiteSpace(abilityName))
                    result.Add(string.IsNullOrWhiteSpace(description) ? abilityName : $"{abilityName}: {description}");
            }
        }
        return result;
    }

    private static void ValidateId(string id)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Contains('/') || id.Contains('\\'))
            throw new ArgumentException("Некоректний ідентифікатор API.", nameof(id));
    }

    private static string Humanize(string id) => string.Join(" ", id.Split('-', StringSplitOptions.RemoveEmptyEntries).Select(x => char.ToUpperInvariant(x[0]) + x[1..]));
}
