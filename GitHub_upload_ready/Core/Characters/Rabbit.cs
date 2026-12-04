namespace Game.Core.Characters;

/// <summary>
/// Represents a rabbit with a powerful quick strike.
/// </summary>
public class Rabbit : Character
{
    public Rabbit(string name)
        : base(name, health: 95, armor: 5, attackPower: 10)
    {
    }

    /// <summary>
    /// Deals bonus damage with a quick strike.
    /// </summary>
    public override void UseAbility(Character target)
    {
        Console.WriteLine($"{Name} uses Quick Strike!");

        target.ReceiveAbilityDamage(25, Name);
    }
}