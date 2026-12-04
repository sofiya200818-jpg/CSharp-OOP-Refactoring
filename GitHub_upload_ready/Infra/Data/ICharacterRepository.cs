using Game.Core.Characters;

namespace Infra.Data;

public interface ICharacterRepository
{
    void Add(Character character);
    bool TryGet(string name, out Character? character);
    IReadOnlyCollection<Character> GetAll();
}
