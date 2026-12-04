using System.Text.Json;
using Game.Core.Characters;

namespace Infra.Data;

/// <summary>Зберігає каталог персонажів у JSON, включно з імпортованими персонажами API.</summary>
public sealed class JsonCharacterRepository : ICharacterRepository
{
    private readonly string _filePath;
    private readonly Dictionary<string, Character> _characters = new(StringComparer.OrdinalIgnoreCase);
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonCharacterRepository(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(Environment.CurrentDirectory, "data", "characters.json");
        Load();
    }

    public void Add(Character character)
    {
        ArgumentNullException.ThrowIfNull(character);
        _characters[character.Name] = character;
        Save();
    }

    public bool TryGet(string name, out Character? character) => _characters.TryGetValue(name, out character);
    public IReadOnlyCollection<Character> GetAll() => _characters.Values.ToArray();

    private void Load()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            var records = JsonSerializer.Deserialize<List<CharacterRecord>>(File.ReadAllText(_filePath), Options) ?? [];
            foreach (var record in records)
            {
                Character? character = record.Type.ToLowerInvariant() switch
                {
                    "rabbit" => new Rabbit(record.Name),
                    "wolf" => new Wolf(record.Name),
                    "genshin" => new GenshinCharacter(record.ApiId ?? record.Name, record.Name,
                        record.Description ?? string.Empty, record.Element ?? "Unknown",
                        record.WeaponType ?? "Unknown", record.Rarity, record.Abilities ?? Array.Empty<string>()),
                    _ => null
                };
                if (character is not null) _characters[character.Name] = character;
            }
        }
        catch (JsonException) { /* Пошкоджений каталог не блокує запуск програми. */ }
    }

    private void Save()
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var records = _characters.Values.Select(c => c switch
        {
            GenshinCharacter g => new CharacterRecord(g.Name, "genshin", g.ApiId, g.Description,
                g.Element, g.WeaponType, g.Rarity, g.Abilities.ToArray()),
            Rabbit r => new CharacterRecord(r.Name, "rabbit"),
            Wolf w => new CharacterRecord(w.Name, "wolf"),
            _ => new CharacterRecord(c.Name, "unknown")
        }).ToList();
        File.WriteAllText(_filePath, JsonSerializer.Serialize(records, Options));
    }

    private sealed record CharacterRecord(string Name, string Type, string? ApiId = null,
        string? Description = null, string? Element = null, string? WeaponType = null,
        int Rarity = 4, string[]? Abilities = null);
}
