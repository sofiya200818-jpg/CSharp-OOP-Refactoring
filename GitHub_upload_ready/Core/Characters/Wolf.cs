namespace Game.Core.Characters;

/// <summary>
/// Represents a wolf with a defensive roar.
/// </summary>
public class Wolf : Character
{
    public Wolf(string name)
        : base(name, health: 115, armor: 10, attackPower: 15)
    {
    }

    /// <summary>
    /// Uses a roar to strengthen the wolf's armor.
    /// </summary>
    public override void UseAbility(Character target)
    {
        Console.WriteLine($"{Name} uses Defensive Roar!");
        Defend(10);
    }
}