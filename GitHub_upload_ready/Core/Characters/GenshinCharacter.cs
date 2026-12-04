namespace Game.Core.Characters;

/// <summary>Ігровий персонаж, створений на основі даних зовнішнього API.</summary>
public sealed class GenshinCharacter : Character
{
    public string ApiId { get; }
    public string Description { get; }
    public string Element { get; }
    public string WeaponType { get; }
    public int Rarity { get; }
    public IReadOnlyList<string> Abilities { get; }

    public GenshinCharacter(string apiId, string name, string description, string element,
        string weaponType, int rarity, IReadOnlyList<string>? abilities = null)
        : base(name, HealthFor(rarity), ArmorFor(rarity), AttackFor(rarity))
    {
        ApiId = apiId;
        Description = description;
        Element = element;
        WeaponType = weaponType;
        Rarity = Math.Clamp(rarity, 1, 5);
        Abilities = abilities ?? Array.Empty<string>();
    }

    public override void UseAbility(Character target)
    {
        Console.WriteLine($"{Name} використовує особливу здібність!");
        target.ReceiveAbilityDamage(10 + Rarity * 5, Name);
    }

    private static int HealthFor(int rarity) => 70 + Math.Clamp(rarity, 1, 5) * 10;
    private static int ArmorFor(int rarity) => 2 + Math.Clamp(rarity, 1, 5) * 2;
    private static int AttackFor(int rarity) => 5 + Math.Clamp(rarity, 1, 5) * 3;
}
