using Game.Core.Characters;

namespace Game.Core.Items;

/// <summary>
/// Represents an item that can improve a character's stats.
/// </summary>
public abstract class Equipment
{
    public string Name { get; }
    public int AttackBonus { get; }
    public int ArmorBonus { get; }

    protected Equipment(string name, int attackBonus, int armorBonus)
    {
        Name = name;
        AttackBonus = attackBonus;
        ArmorBonus = armorBonus;
    }

    /// <summary>
    /// Applies the item's bonuses to a character.
    /// </summary>
    public void ApplyTo(Character character)
    {
        character.IncreaseAttack(AttackBonus);
        character.IncreaseArmor(ArmorBonus);

        Console.WriteLine(
            $"Attack +{AttackBonus}, Armor +{ArmorBonus}");
    }
}