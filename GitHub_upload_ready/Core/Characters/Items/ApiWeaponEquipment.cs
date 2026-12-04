namespace Game.Core.Items;

/// <summary>Зброя з API. Оскільки API не надає бойові характеристики в цьому завданні,
/// бонуси формуються за рідкістю предмета.</summary>
public sealed class ApiWeaponEquipment : Equipment
{
    public string ApiId { get; }
    public string Description { get; }
    public string WeaponType { get; }
    public int Rarity { get; }

    public ApiWeaponEquipment(string apiId, string name, string description, string weaponType, int rarity)
        : base(name, AttackBonusFor(rarity), ArmorBonusFor(rarity))
    {
        ApiId = apiId;
        Description = description;
        WeaponType = weaponType;
        Rarity = Math.Clamp(rarity, 1, 5);
    }

    private static int AttackBonusFor(int rarity) => Math.Clamp(rarity, 1, 5) * 3;
    private static int ArmorBonusFor(int rarity) => Math.Clamp(rarity, 1, 5);
}
