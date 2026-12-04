using Game.Core.Characters;

namespace Infra.Data;

/// <summary>Зберігає персонажів у пам'яті під час роботи програми.</summary>
public sealed class InMemoryCharacterRepository : ICharacterRepository
{
    private readonly Dictionary<string, Character> _characters = new(StringComparer.OrdinalIgnoreCase);
    public void Add(Character character) => _characters[character.Name] = character;
    public bool TryGet(string name, out Character? character) => _characters.TryGetValue(name, out character);
    public IReadOnlyCollection<Character> GetAll() => _characters.Values.ToArray();
}
