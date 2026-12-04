namespace Game.Core.Items;

/// <summary>
/// Represents a magical sword that increases attack and armor.
/// </summary>
public class MagicSword : Equipment
{
    public MagicSword()
        : base("Magic Sword", attackBonus: 15, armorBonus: 5)
    {
    }
}