using Game.Core.Characters;
using Game.Core.Items;

namespace Game.Core.Engine;

/// <summary>Strategy: змінює сценарій гри без переписування класу Game.</summary>
public interface IGameScenario
{
    void Execute(IReadOnlyList<Character> characters);
}

/// <summary>Стандартний сценарій зберігає початкову демонстраційну поведінку.</summary>
public sealed class DefaultGameScenario : IGameScenario
{
    public void Execute(IReadOnlyList<Character> characters)
    {
        Character rabbit = characters[0];
        Character wolf = characters[1];
        Console.WriteLine("\n=== GAME START ===");
        rabbit.Equip(new MagicSword());
        rabbit.Attack(wolf);
        wolf.UseAbility(rabbit);
        rabbit.Heal(10);
        rabbit.UseAbility(wolf);
        wolf.Attack(rabbit);
        Console.WriteLine("\n=== FINAL STATUS ===");
        PrintStatus(rabbit);
        PrintStatus(wolf);
    }
    private static void PrintStatus(Character character) => Console.WriteLine(
        $"{character.Name}: Health = {character.Health}, Armor = {character.Armor}, Attack = {character.AttackPower}");
}

/// <summary>Template Method: визначає незмінний порядок перевірки та виконання ходу.</summary>
public abstract class CharacterTurnTemplate
{
    public void Execute(Character actor, Character target)
    {
        if (!actor.IsAlive || !target.IsAlive) return;
        BeforeAttack(actor, target);
        actor.Attack(target);
        AfterAttack(actor, target);
    }
    protected virtual void BeforeAttack(Character actor, Character target) { }
    protected virtual void AfterAttack(Character actor, Character target) { }
}
public sealed class BasicCharacterTurn : CharacterTurnTemplate { }

/// <summary>Керує грою та делегує сценарій обраній стратегії.</summary>
public class Game
{
    private readonly List<Character> _characters = new();
    private readonly IGameScenario _scenario;
    public Game(IGameScenario? scenario = null) => _scenario = scenario ?? new DefaultGameScenario();
    public void AddCharacter(Character character)
    {
        _characters.Add(character);
        Console.WriteLine($"{character.Name} joins the game.");
    }
    public void Run()
    {
        if (_characters.Count < 2)
        {
            Console.WriteLine("At least two characters are required.");
            return;
        }
        _scenario.Execute(_characters);
    }
}
