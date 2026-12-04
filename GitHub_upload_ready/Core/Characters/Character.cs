using Game.Core.Items;
namespace Game.Core.Characters;

/// <summary>
/// Represents a base character with common combat behavior.
/// </summary>
public abstract class Character
{
    // Observer: сторонні підписники можуть реагувати на події персонажа без зміни його класу.
    public event Action<string>? ActionPerformed;
    protected void Notify(string message) => ActionPerformed?.Invoke(message);
    private int _health;
    private int _armor;

    public string Name { get; }
    public int Health => _health;
    public int Armor => _armor;
    public int AttackPower { get; private set; }
    public Equipment? EquippedItem { get; private set; }
    public bool IsAlive => _health > 0;

    protected Character(string name, int health, int armor, int attackPower)
    {
        Name = name;
        _health = health;
        _armor = armor;
        AttackPower = attackPower;
    }

    /// <summary>
    /// Attacks another character.
    /// </summary>
    public void Attack(Character target)
    {
        if (!IsAlive || !target.IsAlive)
        {
            Console.WriteLine("An inactive character cannot attack.");
            return;
        }

        Console.WriteLine($"{Name} attacks {target.Name}!");
        Notify($"{Name} attacks {target.Name}");
        target.TakeDamage(AttackPower);
    }

    /// <summary>
    /// Restores health without exceeding the maximum.
    /// </summary>
    public void Heal(int amount)
    {
        if (!IsAlive || amount <= 0)
        {
            return;
        }

        _health = Math.Min(_health + amount, 120);
        Console.WriteLine($"{Name} heals. Health: {Health}");
        Notify($"{Name} healed to {Health}");
    }

    /// <summary>
    /// Increases armor for the next incoming attack.
    /// </summary>
    public void Defend(int amount)
    {
        if (!IsAlive || amount <= 0)
        {
            return;
        }

        _armor += amount;
        Console.WriteLine($"{Name} increases armor to {Armor}.");
        Notify($"{Name} increased armor to {Armor}");
    }

    /// <summary>
    /// Uses a character-specific ability.
    /// </summary>
    public abstract void UseAbility(Character target);

    /// <summary>
    /// Equips an item and applies its stat bonuses.
    /// </summary>
    public void Equip(Equipment item)
    {
        ArgumentNullException.ThrowIfNull(item);
        item.ApplyTo(this);
        EquippedItem = item;
        Console.WriteLine($"{Name} equips {item.Name}.");
        Notify($"{Name} equipped {item.Name}");
    }

    /// <summary>Відновлює бойові характеристики під час завантаження збереженої гри.</summary>
    public void RestoreCombatState(int health, int armor, int attackPower)
    {
        if (health < 0 || health > 120 || armor < 0 || attackPower < 0)
            throw new ArgumentOutOfRangeException(nameof(health), "Некоректні бойові характеристики.");
        _health = health;
        _armor = armor;
        AttackPower = attackPower;
    }

    internal void IncreaseAttack(int amount)
    {
        AttackPower += amount;
    }

    internal void IncreaseArmor(int amount)
    {
        _armor += amount;
    }

    private void TakeDamage(int damage)
    {
        int actualDamage = Math.Max(1, damage - _armor);
        _health = Math.Max(0, _health - actualDamage);

        Console.WriteLine(
            $"{Name} receives {actualDamage} damage. Health: {Health}");
    }
/// <summary>
    /// Applies damage caused by a special ability.
    /// </summary>
    public void ReceiveAbilityDamage(int damage, string sourceName)
    {
        if (!IsAlive || damage <= 0)
        {
            return;
        }

        Console.WriteLine($"{sourceName}'s ability hits {Name}!");
        TakeDamage(damage);
    }
}